const cp=require('node:child_process'), fs=require('node:fs'), path=require('node:path');
const root=path.resolve(__dirname,'../..'), app=path.join(root,'apps','patient-miniapp');
const win=process.platform==='win32', children=new Set();
const marker=path.join(root,'data','started.txt');
const api='http://127.0.0.1:5000', web='http://127.0.0.1:5001', h5='http://127.0.0.1:5173';
const git=(...args)=>cp.execFileSync('git',args,{cwd:root,encoding:'utf8'}).trim();
let stopping=false;
function stop(code){
 if(stopping)return;
 stopping=true;
 for(const c of children){
   if(!c.pid||c.exitCode!==null)continue;
   if(win)cp.spawnSync('taskkill.exe',['/T','/F','/PID',String(c.pid)],{stdio:'ignore'});
   else {try{process.kill(-c.pid,'SIGTERM')}catch{}}
 }
 process.exit(code);
}
function start(exe,args,cwd,extra){
 const c=cp.spawn(exe,args,{cwd,env:{...process.env,...extra},stdio:'inherit',detached:!win});
 children.add(c);
 c.on('error',e=>{console.error(e);stop(1)});
 c.on('exit',(code,signal)=>{children.delete(c);if(!stopping){console.error(exe,'stopped:',code,signal);stop(1)}});
}
function npm(args,watch=false){
 const cmd=win?'cmd.exe':'npm', params=win?['/d','/c','npm.cmd',...args]:args;
 if(watch)start(cmd,params,app,{VITE_API_BASE_URL:api});
 else cp.execFileSync(cmd,params,{cwd:app,stdio:'inherit'});
}
async function waitFor(label,fn){
 let error;
 for(let i=0;i<120;i++){
  try{if(await fn())return;}catch(e){error=e}
  await new Promise(resolve=>setTimeout(resolve,1000));
 }
 throw Error(label+' did not become ready: '+(error||'check logs'));
}
const get=url=>fetch(url,{signal:AbortSignal.timeout(2000),redirect:'error'});
async function main(){
 if(+process.versions.node.split('.')[0]<22)throw Error('Install Node.js 22');
 for(const port of [5000,5001,5173])await new Promise((ok,fail)=>{
  const s=require('node:net').createServer();
  s.once('error',()=>fail(Error('Port '+port+' already in use. Stop the previous session.')));
  s.listen(port,'127.0.0.1',()=>s.close(ok));
 });
 fs.rmSync(marker,{force:true});
 const sha=git('rev-parse','HEAD');
 const clean=!git('status','--porcelain');
 const lock=fs.existsSync(path.join(app,'package-lock.json'));
 const stamp=path.join(app,'node_modules','.hp-inputs');
 const hash=require('node:crypto').createHash('sha256')
   .update(fs.readFileSync(path.join(app,'package.json'))).update(process.versions.node)
   .update(lock?fs.readFileSync(path.join(app,'package-lock.json')):'').digest('hex');
 if(!fs.existsSync(stamp)||fs.readFileSync(stamp,'utf8')!==hash){
   npm(lock?['ci','--no-audit','--no-fund']:['install','--no-package-lock','--no-audit','--no-fund']);
   fs.writeFileSync(stamp,hash);
 }
 const common={DOTNET_ENVIRONMENT:'Development',ASPNETCORE_ENVIRONMENT:'Development',
   Admin__ApiKey:require('node:crypto').randomBytes(32).toString('hex')};
 for(const name of ['Api','Web']){
  const cwd=path.join(root,'src','HospitalPatient.'+name);
  cp.execFileSync('dotnet',['build','-c','Debug'],{cwd,stdio:'inherit'});
 }
 function serve(name,addr,extra){
  start('dotnet',['run','--no-build','--no-launch-profile','--','--urls',addr],
    path.join(root,'src','HospitalPatient.'+name),{...common,...extra});
 }
 serve('Api',api,{Database__Provider:'SQLite',Cors__AllowedOrigins__0:h5});
 await waitFor('SQLite API',async()=> (await (await get(api+'/')).json()).database==='SQLite');
 for(const endpoint of ['departments','doctors','schedules?doctorId=dr01','appointments?patientId=local-demo']){
   const r=await get(api+'/api/v1/booking/'+endpoint);
   if(!r.ok)throw Error(endpoint+' HTTP '+r.status);
   const body=await r.json();
   if(!body.success||!body.data?.length)throw Error('No sample results: '+endpoint);
 }
 serve('Web',web,{Api__BaseUrl:api+'/'});
 await waitFor('Blazor',async()=> (await get(web+'/health')).ok);
 const wx=path.join(app,'dist','dev','mp-weixin');
 const since=Date.now()-2500;
 npm(['run','dev:h5','--','--host','127.0.0.1','--port','5173'],true);
 npm(['run','dev:mp-weixin'],true);
 await waitFor('H5',async()=> (await get(h5)).ok);
 await waitFor('WeChat',()=>['app.js','app.json'].every(f=>fs.statSync(path.join(wx,f)).mtimeMs>=since));
 if(clean&&git('rev-parse','HEAD')===sha&&!git('status','--porcelain')){
  fs.mkdirSync(path.dirname(marker),{recursive:true});
  fs.writeFileSync(marker,sha);
 }else console.warn('Working tree changed. Commit and restart before packaging.');
 console.log('\nREADY',sha,'\nH5:',h5,'\nBlazor:',web,'\nAPI:',api,'\nWeChat:',wx,
   '\nDemo phone: 13800000001\nCtrl+C to stop all services.');
}
process.on('SIGINT',()=>stop(0));
process.on('SIGTERM',()=>stop(0));
main().catch(e=>{console.error(e.message);stop(1)});

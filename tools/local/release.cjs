const fs=require('node:fs'), path=require('node:path'), cp=require('node:child_process'), crypto=require('node:crypto');
const root=path.resolve(__dirname,'../..');
const host='192.168.80.22', remote='root@'+host, base='http://'+host+':18080';
const src=root, out=path.join(root,'publish');
function run(cmd,args,cwd=root,read=false,env={}){
 console.log('>',cmd,...args);
 const r=cp.spawnSync(cmd,args,{cwd,stdio:read?['inherit','pipe','inherit']:'inherit',encoding:'utf8',env:{...process.env,...env}});
 if(r.error) throw r.error;
 if(r.status!==0) throw Error(cmd+' failed: '+r.status);
 return read?r.stdout.trim():'';
}
function digest(file){return crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex')}
function build(){
 if(+process.versions.node.split('.')[0]<22) throw Error('Install Node.js 22');
 const git=(...args)=>run('git',args,src,true);
 if(git('status','--porcelain')) throw Error('Uncommitted changes. Commit and retest before packaging.');
 const revision=git('rev-parse','HEAD');
 const verified=path.join(root,'data','started.txt');
 if(!fs.existsSync(verified)||fs.readFileSync(verified,'utf8').trim()!==revision)
   throw Error('Run start_local.bat and test this commit first.');
 const id=Date.now()+'-'+revision.slice(0,12);
 const dir=path.join(out,id),work=path.join(dir,'work'),stage=path.join(dir,'stage'),app=path.join(work,'apps','patient-miniapp');
 for(const d of [work,stage])fs.mkdirSync(d,{recursive:true});
 const archive=path.join(dir,'src.tar');
 run('git',['archive','--format=tar','-o',archive,revision],src);
 run('tar',['-xf',archive,'-C',work]);fs.unlinkSync(archive);
 run('dotnet',['build','HospitalPatient.sln','-c','Release'],work);
 for(const name of ['Api','Web']){
 const proj='HospitalPatient.'+name, dest=path.join(stage,name);
 run('dotnet',['publish','src/'+proj+'/'+proj+'.csproj','-c','Release','-r','linux-x64','--self-contained','true','-o',dest],work);
 fs.accessSync(path.join(dest,proj));
 for(const f of fs.readdirSync(dest).filter(f=>/^appsettings.*\.json$/i.test(f))){
 const file=path.join(dest,f), cfg=JSON.parse(fs.readFileSync(file,'utf8').replace(/^\uFEFF/,''));
 delete cfg.ConnectionStrings;delete cfg.Admin;
 if(name==='Api')cfg.Database={Provider:'MySql'};
 fs.writeFileSync(file,JSON.stringify(cfg,null,2));
 }
 }
 const npm=(...args)=>process.platform==='win32'?run('cmd.exe',['/d','/c','npm.cmd',...args],app,false,{VITE_API_BASE_URL:base}):run('npm',args,app,false,{VITE_API_BASE_URL:base});
 npm(fs.existsSync(path.join(app,'package-lock.json'))?'ci':'install','--no-audit','--no-fund');
 for(const target of ['h5','mp-weixin']){
 npm('run','build:'+target);
 const from=path.join(app,'dist','build',target);
 fs.accessSync(path.join(from,target==='h5'?'index.html':'app.json'));
 fs.cpSync(from,path.join(target==='h5'?stage:dir,target),{recursive:true});
 }
 fs.cpSync(path.join(work,'deploy','mysql'),path.join(dir,'mysql'),{recursive:true});
 const file=path.join(dir,'linux-x64.tar.gz');
 run('tar',['-czf',file,'-C',stage,'Api','Web','h5']);
 fs.rmSync(stage,{recursive:true});
 const sha=digest(file);
 const templates=path.join(work,'tools','local');
 for(const name of ['deploy.template','install.sh','README.txt'])
   fs.writeFileSync(path.join(dir,name),fs.readFileSync(path.join(templates,name),'utf8').replace(/\r\n/g,'\n'));
 fs.rmSync(work,{recursive:true});
 const installerSha=digest(path.join(dir,'install.sh'));
 const script=['#!/bin/bash','set -eu','cd "$(dirname "$0")"',
 'echo "'+installerSha+'  install.sh" | sha256sum -c -',
 'exec bash install.sh '+id+' '+sha+' '+host,''].join('\n');
 fs.writeFileSync(path.join(dir,'deploy.sh'),script);
 const bat=fs.readFileSync(path.join(dir,'deploy.template'),'utf8')
 .replaceAll('@ID@',id).replaceAll('@REMOTE@',remote).replaceAll('@BASE@',base).replace(/\r?\n/g,'\r\n');
 fs.writeFileSync(path.join(dir,'ops_deploy.bat'),bat);
 fs.unlinkSync(path.join(dir,'deploy.template'));
 const name='HospitalPatient-Offline-'+id+'.zip';
 const files=['ops_deploy.bat','deploy.sh','install.sh','linux-x64.tar.gz','mysql','README.txt'];
 if(process.platform==='win32'){
 run('tar',['-a','-cf',name,...files],dir);
 }else run('zip',['-q','-r',name,...files],dir);
 const dest=path.join(out,name);
 const zip=path.join(dir,name);
 const fd=fs.openSync(zip,'r'), header=Buffer.alloc(4);
 fs.readSync(fd,header,0,4,0);fs.closeSync(fd);
 if(header.toString('hex')!=='504b0304')throw Error('ZIP format required. Use Windows built-in tar.exe.');
 fs.renameSync(zip,dest);
 fs.writeFileSync(dest+'.sha256',digest(dest)+'  '+name+'\n');
 console.log('TRANSFER ONLY:',dest);
 console.log('WeChat (local only):',path.join(dir,'mp-weixin'));
}
try{build();console.log('SUCCESS')}catch(e){console.error('STOP:',e.message);process.exitCode=1}

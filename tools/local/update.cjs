const {execFileSync}=require('node:child_process');
const root=require('node:path').resolve(__dirname,'../..');
const git=(...args)=>execFileSync('git',args,{cwd:root,encoding:'utf8',stdio:['inherit','pipe','inherit']}).trim();
const branch='feature/local-sqlite', upstream='feature/standalone-sqlsugar-api';
if(git('branch','--show-current')!==branch||git('status','--porcelain'))
  throw Error('Switch to '+branch+' with a clean working tree first.');
for(const b of [branch,upstream]) git('fetch','origin','refs/heads/'+b+':refs/remotes/origin/'+b);
for(const b of [branch,upstream]){
 const ref='origin/'+b;
 if(git('merge-base','HEAD',ref)===git('rev-parse',ref))continue;
 console.log('Merging '+ref+' locally. Nothing is pushed.');
 try {console.log(git('merge','--no-edit',ref));}
 catch(e){
   try{git('rev-parse','-q','--verify','MERGE_HEAD');git('merge','--abort');}catch{}
   throw Error('Merge stopped. Check git status and Git user.name/user.email. '+e.message);
 }
}
console.log(git('log','-1','--oneline'));

HospitalPatient 联调 | 本地 SQLite 与离线 MySQL

Windows 安装 Git、Node.js 22、.NET 10 SDK。首次启动需要访问 npm 和 NuGet。
git clone -b feature/local-sqlite https://github.com/flyluo55-prog/xiaochengxu.git D:\HP-Local
在仓库根目录双击 start_local.bat。首次要安装依赖，等 READY 再打开 http://127.0.0.1:5173 或后台 http://127.0.0.1:5001 。API 根路径 http://127.0.0.1:5000/ 应显示 SQLite。仅用模拟信息，开发登录没有短信认证。微信开发者工具导入 apps\patient-miniapp\dist\dev\mp-weixin，地址只供本机模拟器调试，不供手机直连。Ctrl+C 结束。
测试手机号 13800000001，首次含一条明天的预约。验证其他时段预约、重复提交、取消、重新预约，重启后核对记录保留。数据库放在 data/hospital_patient.db。需要重置时停止程序并备份、重命名整个 data 目录。SQLite 不能替代 MySQL 并发和上线验收。
update_local.bat 只在干净的 feature/local-sqlite 分支运行，拉取本分支和伙伴的 feature/standalone-sqlsugar-api，自动本地合并，可产生本地合并提交，需要配置 Git 提交身份。不会推送。冲突时尝试取消本次合并并停止。启动不会更新代码。
手测通过后双击 pack_only.bat，只对同一已启动的干净提交做 Release 打包，不拉取远程代码。版本标记只记录启动检查通过，不代表手测通过。打包时仍需联网恢复依赖。看到 SUCCESS 后，把 publish 下本次生成的 HospitalPatient-Offline-版本号.zip 交给对方。微信发布产物另存在 publish/版本号/mp-weixin。服务器使用原先的内网测试模式，不修改现有 HTTPS 站点。
二、在对方 Windows 电脑
完整解压上述离线发布 ZIP 到一个新目录，不要在压缩包里直接运行。只需 Windows 自带的 OpenSSH 客户端 ssh.exe、scp.exe，能访问 192.168.80.22 的 SSH 22 端口。无需 GitHub、外网、Node、Git 或 SDK。
先核对服务器及数据库准备情况，再双击 ops_deploy.bat。默认 root 登录，首次请核对 SSH 主机指纹，未配置密钥时会多次询问 SSH 密码。
若电脑没有 OpenSSH，直接使用 MobaXterm 的 SFTP 二进制传输，将解压后的 linux-x64.tar.gz、install.sh、deploy.sh 三个文件放在服务器同一新目录，不要转换换行符。在该目录内以 root 执行 bash deploy.sh 即可。
服务器须事先有 openEuler x86_64、MySQL 8、systemd、nginx（/etc/nginx/mime.types，支持 -e）、curl、openssl、tar 和常用系统命令。/data 允许执行。不会联网安装系统软件。

三、首次准备数据库
解压目录下 mysql 中是本次版本的 SQL。按本次核对的 5b07f77 版本，新建测试库用 001_booking_schema.sql 和 003_create_patients.sql，001 会写入演示数据。用数据库管理工具在测试 MySQL 上依次执行。002 仅给缺 patient_name 的旧 appointments 表，004 仅给旧身份证结构的 patients 表。已有库先备份核实字段，禁止直接全量重放。脚本跟随最新分支，数据库变更需自行审核。
数据库就绪后再运行 ops_deploy.bat。首次提示 MySQL connection string 时输入完整单行连接串（隐藏输入，不支持单引号），使用已授权的专用测试账号，例如
Server=127.0.0.1;Port=3306;Database=hospital_patient;User=hp_test;Password=替换密码;CharSet=utf8mb4;
存放在 /data/applications/hp-test/api.env，后台密钥随机生成在 admin.env。改密码时在服务器修改 api.env 后重启 hp-test-api。不要把这两个文件发给别人。

部署会创建 hpminitest 系统账号和 hp-test-api、hp-test-web、hp-test-h5 三个 systemd 服务并设为开机启动。API 本机 15080，后台本机 15081，独立 Nginx 监听 192.168.80.22:18080，不改原 Nginx 配置。仅允许 192.168.80.0/24 访问 H5 和患者 API。防火墙不自动修改。HTTP 明文，仅限隔离测试网和模拟数据，不映射公网。
H5 访问 http://192.168.80.22:18080/
后台可运行 ssh -N -L 15081:127.0.0.1:15081 root@192.168.80.22，保持窗口开启，浏览器访问 http://127.0.0.1:15081/
微信开发者工具导入联网电脑的 publish\版本号\mp-weixin。仓库 AppID 为空，按实际项目配置。内网 HTTP 地址只用于开发联调，正式版需另配 HTTPS 合法域名、真实 AppID 及审核发布。不会上传到微信。
发布检查两个 /health、H5 首页及科室接口 HTTP 200，不验证登录、预约和写库。失败时尝试切回上个版本，首次失败停止新服务。排错命令
journalctl -u hp-test-api -u hp-test-web -u hp-test-h5 -n 80 --no-pager
readlink /data/applications/hp-test/current
服务器保留 /data/deploy/hp-* 和 /data/applications/hp-test/releases 下的旧包，本地保留 publish 历史，定期检查空间，只清理确认不再使用的版本。

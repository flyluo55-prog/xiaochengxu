#!/bin/bash
set -Eeuo pipefail
export PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin:$PATH
[[ $EUID == 0 && $1 =~ ^[0-9]{13}-[0-9a-f]{12,40}$ && $2 =~ ^[a-f0-9]{64}$ && $3 == 192.168.80.22 ]] || { echo "Invalid host, user or release"; exit 1; }
umask 022
for bin in runuser ip useradd curl nginx flock systemctl sha256sum openssl ss; do command -v "$bin" >/dev/null || { echo "Missing $bin"; exit 1; }; done
ip -4 addr show | grep -F "inet $3/" >/dev/null || { echo 'Wrong target host'; exit 1; }
exec 9>/run/hp-test.lock
flock -n 9 || exit 1
echo "$2  linux-x64.tar.gz" | sha256sum -c -
base=/data/applications/hp-test
mkdir -p "$base/releases"
old=$(readlink "$base/current" || :)
[[ ! -e "$base/current" || -L "$base/current" ]]
if [[ -z $old ]]; then
 for u in hp-test-api hp-test-web hp-test-h5; do
 if systemctl cat "$u" >/dev/null 2>&1; then echo "Existing unit: $u"; exit 1; fi
 done
fi
for entry in api:15080 web:15081 h5:18080; do
 if [[ -n $(ss -H -lnt "sport = :${entry#*:}") ]] && ! systemctl is-active --quiet "hp-test-${entry%:*}"; then echo "Port in use: $entry"; exit 1; fi
done
id hpminitest >/dev/null 2>&1 || useradd --system --home-dir /var/lib/hpminitest --create-home --shell /sbin/nologin hpminitest
mkdir -p /var/lib/hpminitest
chown hpminitest /var/lib/hpminitest
if [[ ! -s $base/api.env ]]; then
 read -rsp 'MySQL connection string (hidden, one line): ' conn
 echo
 [[ -n $conn && $conn != *"'"* ]] || { echo 'Empty string or unsupported single quote'; exit 1; }
 (umask 077; printf "ConnectionStrings__MySql='%s'\n" "$conn" > "$base/api.env")
 unset conn
fi
if [[ ! -s $base/admin.env ]]; then
 (umask 077; echo "Admin__ApiKey=$(openssl rand -hex 32)" > "$base/admin.env")
fi
chmod 600 "$base/"*.env
new=$(mktemp -d "$base/releases/$1.XXXXXX")
chmod 755 "$new"
tar --no-same-owner -xzf linux-x64.tar.gz -C "$new"
chmod -R a+rX "$new"
chmod 755 "$new/Api/HospitalPatient.Api" "$new/Web/HospitalPatient.Web"
ng=$(command -v nginx)
cat > "$new/site.conf" <<CONF
worker_processes 1;
pid /var/lib/hpminitest/nginx.pid;
error_log stderr;
events { worker_connections 512; }
http {
 include /etc/nginx/mime.types;
 access_log off;
 client_body_temp_path /var/lib/hpminitest/body;
 proxy_temp_path /var/lib/hpminitest/proxy;
 fastcgi_temp_path /var/lib/hpminitest/fastcgi;
 uwsgi_temp_path /var/lib/hpminitest/uwsgi;
 scgi_temp_path /var/lib/hpminitest/scgi;
 server {
 listen $3:18080;
 allow 192.168.80.0/24;
 deny all;
 root $new/h5;
 location ^~ /api/v1/admin { return 403; }
 location /api/ { proxy_pass http://127.0.0.1:15080; }
 location / { try_files \$uri \$uri/ /index.html; }
 }
}
CONF
runuser -u hpminitest -- "$ng" -t -p /var/lib/hpminitest/ -c "$new/site.conf" -e stderr
for name in api web h5; do
 case $name in
 api) dir=Api; start="$base/current/Api/HospitalPatient.Api"; opts="EnvironmentFile=$base/api.env
EnvironmentFile=$base/admin.env
Environment=ASPNETCORE_URLS=http://127.0.0.1:15080" ;;
 web) dir=Web; start="$base/current/Web/HospitalPatient.Web"; opts="EnvironmentFile=$base/admin.env
Environment=ASPNETCORE_URLS=http://127.0.0.1:15081
Environment=Api__BaseUrl=http://127.0.0.1:15080/" ;;
 h5) dir=h5; start="$ng -p /var/lib/hpminitest/ -c $base/current/site.conf -e stderr -g 'daemon off;'"; opts='' ;;
 esac
 unit=/etc/systemd/system/hp-test-$name.service
 if [[ -f $unit ]]; then grep -qx '# hp-test managed' "$unit" || exit 1; continue; fi
 cat > "$unit" <<UNIT
# hp-test managed
[Unit]
After=network-online.target
Wants=network-online.target
[Service]
User=hpminitest
WorkingDirectory=$base/current/$dir
Environment=ASPNETCORE_ENVIRONMENT=Production
$opts
ExecStart=$start
Restart=on-failure
RestartSec=4
NoNewPrivileges=true
[Install]
WantedBy=multi-user.target
UNIT
done
units=(hp-test-api hp-test-web hp-test-h5)
systemctl daemon-reload
switch_to(){ ln -sfn "$1" "$base/.switch"; mv -Tf "$base/.switch" "$base/current"; }
rollback(){
 trap - ERR
 set +e
 echo 'Deployment failed. Check journalctl -u hp-test-api -u hp-test-web -u hp-test-h5'
 systemctl stop "${units[@]}"
 if [[ -n $old ]]; then
 switch_to "$old" && systemctl restart "${units[@]}" && echo 'Previous release restarted; verify health.'
 else
 rm -f "$base/current"
 systemctl disable "${units[@]}"
 for u in "${units[@]}"; do rm -f "/etc/systemd/system/$u.service"; done
 systemctl daemon-reload
 fi
 exit 1
}
switch_to "$new"
trap rollback ERR
systemctl restart "${units[@]}"
check(){
 local code
 for i in {1..20}; do
 code=$(curl --noproxy '*' -s --max-time 3 -o /dev/null -w '%{http_code}' "$1" || :)
 if [[ $code == 200 ]]; then echo "OK $1"; return 0; fi
 sleep 1
 done
 echo "Failed $1 ($code)"; return 1
}
check http://127.0.0.1:15080/health
check http://127.0.0.1:15081/health
check "http://$3:18080/"
check "http://$3:18080/api/v1/booking/departments"
systemctl enable "${units[@]}"
trap - ERR
echo "Active: $new"

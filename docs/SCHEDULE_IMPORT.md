# 排班导入说明

后台地址：/admin/schedules

## 文件格式

支持 .xlsx 和 UTF-8 BOM CSV（下载模板可直接用 Windows Excel 打开，不应再出现中文乱码）。第一行必须包含以下列名：

| 列名 | 必填 | 示例 |
|---|---|---|
| 科室名称 | 是 | 心血管内科 |
| 医生姓名 | 是 | 王建国 |
| 出诊日期 | 是 | 2026-12-22 |
| 时段 | 是 | 上午 / 下午 |
| 开始时间 | 是 | 08:30 |
| 结束时间 | 是 | 11:30 |
| 号源总数 | 是 | 20 |

科室名称和医生姓名需要与已维护的基础资料完全一致。日期仅允许今天至未来 365 天；单文件最多 5,000 行、10 MB；号源总数为 1–500。

## 导入规则

1. 先预览，不会在预览阶段写入数据库。
2. 检查科室、医生、日期、时间和号源数量。
3. 检查文件内重复排班，以及数据库已有排班的时间冲突。
4. 页面只提交校验通过的行。
5. 提交时服务端再次校验；遇到冲突整批回滚，不覆盖已有排班。
6. 新建排班的 booked_count=0、status=Available、fee=0。当前版本不实现支付。

## API

- GET /api/v1/admin/schedules?from=yyyy-MM-dd&to=yyyy-MM-dd
- POST /api/v1/admin/schedules/import/preview (multipart/form-data, field: file)
- POST /api/v1/admin/schedules/import/commit (JSON)

后台接口需要请求头 X-Admin-Key。开发环境分别为 API 和 Web 设置环境变量 Admin__ApiKey，且两者使用同一个随机密钥。不要将密钥提交到 Git。当前仅是单密钥开发期保护，正式部署前应替换为管理员身份认证、角色权限和操作审计。

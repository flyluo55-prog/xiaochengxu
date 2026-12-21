# patient-miniapp

医院患者服务微信小程序产品模型。

当前阶段：**纯前端 Mock 演示，不连接医院真实接口，不连接微信支付。**

## 已实现模型页

```text
首页
就医服务
消息中心
我的

预约挂号
我的预约
排队候诊
检查预约

门急诊缴费
报告查询
门诊病历
处方用药
电子票据

体检服务
就诊人管理
就诊导航
健康科普
意见反馈
```

## Mock 数据

统一位于：

```text
src/mock/data.ts
```

当前包含：

- 当前就诊人及多个家属
- 科室
- 专家医生
- 排班及号源
- 预约记录
- 实时候诊状态
- 检查预约
- 待缴费订单
- 缴费历史
- 检验/检查/体检报告
- 检验结构化指标
- 门诊病历
- 处方用药
- 电子票据
- 体检套餐
- 消息
- 医院公告及停诊提示
- 院内位置
- 健康科普

## 本地运行

安装 Node.js 后：

```bash
cd apps/patient-miniapp
npm install
npm run dev:h5
```

微信小程序：

```bash
npm run dev:mp-weixin
```

再使用微信开发者工具打开生成目录进行预览。

> 当前 `manifest.json` 未填写正式微信 AppId，正式开发时再配置。

## 开发原则

当前页面直接消费 Mock 数据，用于快速确认产品信息结构与交互。

确认模型后再增加 Repository 层：

```text
Page
  ↓
Repository
  ├─ MockRepository
  └─ ApiRepository
```

之后接 HIS/LIS/PACS/EMR/PEIS 时不推翻现有页面结构。

## 相关文档

- `../../docs/MINIAPP_PRODUCT_MODEL.md`
- `../../docs/MINIAPP_FUNCTION_SCOPE.md`
- `../../docs/PROJECT_PLAN.md`

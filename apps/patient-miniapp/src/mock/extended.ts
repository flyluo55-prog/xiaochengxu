export const refundRecords = [
  {
    id: 'rf01',
    businessType: '门诊退费',
    originalOrder: 'pay-20260826-001',
    amount: 78.5,
    applyTime: '2026-09-02 14:20',
    status: '退款处理中',
    progress: [
      { title: '退费申请已受理', time: '09-02 14:20', done: true },
      { title: '医院审核完成', time: '09-02 15:05', done: true },
      { title: '原支付渠道退款', time: '预计1-3个工作日', done: false }
    ]
  }
]

export const servicePrices = [
  { id: 'pr01', category: '挂号', name: '普通门诊诊查费', unit: '次', price: 15 },
  { id: 'pr02', category: '挂号', name: '副主任医师专家门诊诊查费', unit: '次', price: 35 },
  { id: 'pr03', category: '挂号', name: '主任医师专家门诊诊查费', unit: '次', price: 50 },
  { id: 'pr04', category: '检验', name: '血细胞分析（五分类）', unit: '次', price: 35 },
  { id: 'pr05', category: '检查', name: '十二导联心电图', unit: '次', price: 55 },
  { id: 'pr06', category: '检查', name: '胸部CT平扫', unit: '次', price: 260 },
  { id: 'pr07', category: '超声', name: '腹部彩色多普勒超声', unit: '次', price: 180 }
]

export const faqs = [
  { id: 'faq01', category: '预约挂号', question: '预约成功后如何取消？', answer: '进入“我的预约”，选择待就诊记录后点击取消预约。模型阶段仅模拟取消，正式规则以后以医院挂号政策为准。' },
  { id: 'faq02', category: '门诊缴费', question: '支付成功但系统仍显示待缴费怎么办？', answer: '正式系统将提供订单状态查询和自动补偿。若长时间未更新，可通过订单详情发起状态核验。' },
  { id: 'faq03', category: '报告查询', question: '为什么有些检查已经做完但看不到报告？', answer: '报告需要医生审核后才能开放查询。部分特殊检查可能根据医院管理要求延迟开放。' },
  { id: 'faq04', category: '就诊人', question: '可以帮父母或孩子挂号吗？', answer: '可以。一个微信账号可以维护多个就诊人，挂号前请确认当前选择的是正确就诊人。' },
  { id: 'faq05', category: '体检', question: '体检预约后需要注意什么？', answer: '不同套餐要求不同。模型中会在预约详情展示空腹、停药、到院时间等注意事项。' }
]

export const hospitalInfo = {
  name: 'XX医院',
  level: '三级综合医院',
  slogan: '以患者为中心，提供安全、便捷、连续的医疗服务',
  outpatientHours: '08:00-12:00 / 14:00-17:30',
  emergencyHours: '24小时',
  servicePhone: '025-88880000',
  address: 'XX市XX区健康路1号',
  campuses: [
    { name: '主院区', address: 'XX市XX区健康路1号', services: '门急诊、住院、医技、体检' },
    { name: '东院区', address: 'XX市XX区康复路8号', services: '专科门诊、康复、健康管理' }
  ]
}

export const accessibilityOptions = [
  { key: 'elderly', title: '长辈模式', description: '更大字号、更大的点击区域和更精简的首页入口' },
  { key: 'highContrast', title: '增强对比度', description: '增强文字与背景对比，帮助阅读' },
  { key: 'reduceMotion', title: '减少动态效果', description: '降低非必要动画和页面动效' }
]

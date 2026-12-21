export const currentPatient = {
  id: 'p001',
  name: '张三',
  relation: '本人',
  cardNo: 'MZ2026001288',
  maskedIdCard: '3201********1234'
}

export const patients = [
  currentPatient,
  { id: 'p002', name: '李梅', relation: '母亲', cardNo: 'MZ2025006391', maskedIdCard: '3201********5621' },
  { id: 'p003', name: '张小宝', relation: '子女', cardNo: 'MZ2026004720', maskedIdCard: '3201********3012' }
]

export const services = [
  { key: 'registration', title: '预约挂号', subtitle: '专家/普通门诊', route: '/pages/registration/index' },
  { key: 'payment', title: '门急诊缴费', subtitle: '待缴费用', route: '/pages/payment/index' },
  { key: 'reports', title: '报告查询', subtitle: '检查/检验', route: '/pages/reports/index' },
  { key: 'records', title: '门诊病历', subtitle: '历次就诊', route: '/pages/medical-records/index' },
  { key: 'invoice', title: '电子票据', subtitle: '缴费票据', route: '/pages/invoices/index' },
  { key: 'physical', title: '体检服务', subtitle: '预约/报告', route: '/pages/physical-exam/index' },
  { key: 'department', title: '科室介绍', subtitle: '科室导航', route: '/pages/registration/index' },
  { key: 'expert', title: '专家介绍', subtitle: '名医团队', route: '/pages/registration/index' }
]

export const extendedServices = [
  { key: 'queue', title: '排队候诊', subtitle: '实时查看叫号', route: '/pages/queue/index' },
  { key: 'exam-booking', title: '检查预约', subtitle: 'CT/MRI/超声', route: '/pages/exam-booking/index' },
  { key: 'prescriptions', title: '处方用药', subtitle: '处方与用药信息', route: '/pages/prescriptions/index' },
  { key: 'guide', title: '就诊导航', subtitle: '楼层/科室位置', route: '/pages/guide/index' },
  { key: 'appointments', title: '预约记录', subtitle: '查看/取消预约', route: '/pages/appointments/index' },
  { key: 'feedback', title: '意见反馈', subtitle: '建议与满意度', route: '/pages/feedback/index' }
]

export const departments = [
  { id: 'd01', name: '心血管内科', location: '门诊楼3层', summary: '高血压、冠心病、心律失常等', hot: true },
  { id: 'd02', name: '消化内科', location: '门诊楼4层', summary: '胃肠、肝胆胰疾病诊疗', hot: true },
  { id: 'd03', name: '神经内科', location: '门诊楼3层', summary: '脑血管病、头痛、眩晕等', hot: true },
  { id: 'd04', name: '骨科', location: '门诊楼2层', summary: '脊柱、关节及运动损伤', hot: false },
  { id: 'd05', name: '妇科', location: '门诊楼5层', summary: '妇科常见病及专科门诊', hot: false },
  { id: 'd06', name: '儿科', location: '门诊楼1层', summary: '儿童常见病与生长发育', hot: false }
]

export const doctors = [
  { id: 'dr01', departmentId: 'd01', name: '王建国', title: '主任医师', specialty: '冠心病、高血压、心律失常、心力衰竭', rating: 4.9, visitCount: 3258, fee: 50, remaining: 3 },
  { id: 'dr02', departmentId: 'd01', name: '李敏', title: '副主任医师', specialty: '高血压、心血管慢病管理', rating: 4.8, visitCount: 2186, fee: 35, remaining: 8 },
  { id: 'dr03', departmentId: 'd02', name: '陈伟', title: '主任医师', specialty: '胃肠道疾病、消化内镜、肝病', rating: 4.9, visitCount: 2874, fee: 50, remaining: 5 },
  { id: 'dr04', departmentId: 'd03', name: '周宁', title: '主任医师', specialty: '脑血管病、眩晕、头痛、帕金森病', rating: 4.8, visitCount: 1926, fee: 50, remaining: 6 }
]

export const schedules = [
  { id: 's01', doctorId: 'dr01', date: '2026-09-03', week: '今天', period: '上午', time: '09:30', clinic: '专家门诊', fee: 50, remaining: 3 },
  { id: 's02', doctorId: 'dr01', date: '2026-09-04', week: '明天', period: '上午', time: '08:30', clinic: '专家门诊', fee: 50, remaining: 8 },
  { id: 's03', doctorId: 'dr02', date: '2026-09-04', week: '明天', period: '下午', time: '14:00', clinic: '专科门诊', fee: 35, remaining: 12 }
]

export const todayAppointment = {
  id: 'a001',
  department: '心血管内科',
  doctor: '王建国 主任医师',
  visitDate: '2026-09-03',
  visitTime: '09:30',
  location: '门诊楼3层 6诊室',
  queueNumber: 'A027',
  currentNumber: 'A023',
  ahead: 3,
  status: '候诊中'
}

export const appointments = [
  todayAppointment,
  { id: 'a002', department: '消化内科', doctor: '陈伟 主任医师', visitDate: '2026-08-26', visitTime: '10:00', location: '门诊楼4层 3诊室', queueNumber: 'B018', currentNumber: 'B018', ahead: 0, status: '已完成' }
]

export const reports = [
  { id: 'r01', type: '检验', title: '血常规', date: '2026-09-02 10:32', department: '心血管内科', status: '已完成', abnormalCount: 2 },
  { id: 'r02', type: '检查', title: '胸部CT', date: '2026-09-01 15:20', department: '影像科', status: '已完成', abnormalCount: 0 },
  { id: 'r03', type: '检验', title: '肝功能', date: '2026-08-26 09:18', department: '消化内科', status: '已完成', abnormalCount: 1 },
  { id: 'r04', type: '体检', title: '年度健康体检报告', date: '2026-07-18 16:40', department: '健康管理中心', status: '已完成', abnormalCount: 4 }
]

export const labItems = [
  { name: '白细胞计数', result: '6.2', unit: '10^9/L', range: '3.5-9.5', flag: '正常' },
  { name: '血红蛋白', result: '105', unit: 'g/L', range: '115-150', flag: '偏低' },
  { name: '红细胞压积', result: '32.1', unit: '%', range: '35-45', flag: '偏低' },
  { name: '血小板计数', result: '228', unit: '10^9/L', range: '125-350', flag: '正常' }
]

export const unpaidOrders = [
  {
    id: 'pay001',
    visitDate: '2026-09-03',
    department: '心血管内科',
    doctor: '王建国',
    amount: 168.5,
    status: '待缴费',
    items: [
      { name: '血常规', category: '检验', quantity: 1, amount: 35 },
      { name: '肝功能', category: '检验', quantity: 1, amount: 78.5 },
      { name: '十二导联心电图', category: '检查', quantity: 1, amount: 55 }
    ]
  }
]

export const paymentHistory = [
  { id: 'ph01', title: '门诊费用', date: '2026-08-26 10:22', amount: 286.2, status: '支付成功' },
  { id: 'ph02', title: '挂号费', date: '2026-08-26 08:04', amount: 50, status: '支付成功' }
]

export const invoices = [
  { id: 'inv01', number: '3201260900001827', date: '2026-08-26', amount: 286.2, type: '门诊收费票据', status: '已开票' },
  { id: 'inv02', number: '3201260900001698', date: '2026-08-26', amount: 50, type: '挂号收费票据', status: '已开票' }
]

export const medicalRecords = [
  {
    id: 'mr01', date: '2026-08-26', department: '消化内科', doctor: '陈伟 主任医师',
    chiefComplaint: '上腹部不适伴反酸2周',
    presentIllness: '近2周进食后上腹部胀痛，偶有反酸，无明显呕吐。',
    diagnosis: '慢性胃炎',
    treatment: '完善胃镜及幽门螺杆菌相关检查，清淡饮食。',
    advice: '按医嘱服药，如症状加重及时复诊。'
  },
  {
    id: 'mr02', date: '2026-07-12', department: '心血管内科', doctor: '李敏 副主任医师',
    chiefComplaint: '血压升高1月',
    presentIllness: '家庭血压多次高于140/90mmHg，无明显胸痛。',
    diagnosis: '高血压病1级',
    treatment: '建议生活方式干预并规律监测血压。',
    advice: '两周后复诊，携带家庭血压记录。'
  }
]

export const prescriptions = [
  { id: 'rx01', date: '2026-08-26', department: '消化内科', doctor: '陈伟', status: '已取药', medicines: ['奥美拉唑肠溶胶囊 20mg × 14粒', '铝碳酸镁咀嚼片 0.5g × 20片'] },
  { id: 'rx02', date: '2026-07-12', department: '心血管内科', doctor: '李敏', status: '已取药', medicines: ['苯磺酸氨氯地平片 5mg × 14片'] }
]

export const examBookings = [
  { id: 'ex01', name: '胸部CT平扫', department: '医学影像科', date: '2026-09-05', time: '14:30', location: '医技楼2层 CT2室', status: '已预约', notice: '检查前无需空腹，请提前15分钟到达。' },
  { id: 'ex02', name: '腹部彩超', department: '超声医学科', date: '2026-09-08', time: '09:10', location: '医技楼3层 超声5室', status: '已预约', notice: '检查前空腹8小时。' }
]

export const physicalPackages = [
  { id: 'pe01', name: '基础健康体检', tag: '基础筛查', price: 399, suitableFor: '18-45岁一般健康人群', summary: '覆盖血常规、肝肾功能、心电图、腹部彩超等基础项目' },
  { id: 'pe02', name: '中青年全面体检', tag: '热门', price: 899, suitableFor: '25-50岁职场人群', summary: '在基础项目上增加甲状腺、肿瘤标志物及胸部CT' },
  { id: 'pe03', name: '女性专项体检', tag: '女性关爱', price: 1099, suitableFor: '成年女性', summary: '妇科、乳腺、甲状腺及常见女性健康风险筛查' },
  { id: 'pe04', name: '老年健康体检', tag: '长辈推荐', price: 1299, suitableFor: '60岁以上人群', summary: '重点关注心脑血管、骨密度、肿瘤筛查及慢病风险' },
  { id: 'pe05', name: '入职体检', tag: '快速报告', price: 168, suitableFor: '入职、入学等基础健康证明', summary: '常规内外科、血常规、肝功能、胸片等项目' }
]

export const messages = [
  { id: 'm01', type: '报告', title: '您有一份新的检验报告', summary: '血常规报告已完成，可在线查看。', time: '今天 10:35', read: false },
  { id: 'm02', type: '预约', title: '明日就诊提醒', summary: '您预约的心血管内科门诊将于明日 09:30 开诊。', time: '昨天 18:00', read: true },
  { id: 'm03', type: '系统', title: '门诊服务时间调整', summary: '国庆期间门诊安排已更新，请提前查看。', time: '09-01', read: true }
]

export const notices = [
  { id: 'n01', title: '国庆节门急诊工作安排', date: '2026-09-01', level: '重要' },
  { id: 'n02', title: '王建国主任9月6日上午门诊停诊', date: '2026-09-03', level: '停诊' }
]

export const guideLocations = [
  { id: 'g01', name: '门诊服务中心', location: '门诊楼1层大厅', phone: '025-88880001' },
  { id: 'g02', name: '心血管内科', location: '门诊楼3层东区', phone: '025-88880312' },
  { id: 'g03', name: '医学影像科', location: '医技楼2层', phone: '025-88880520' },
  { id: 'g04', name: '健康管理中心', location: '体检楼1-3层', phone: '025-88880666' }
]

export const healthArticles = [
  { id: 'h01', category: '慢病管理', title: '高血压患者在家如何正确测量血压？', source: '健康管理中心', readTime: '5分钟' },
  { id: 'h02', category: '检查须知', title: '做增强CT前需要准备什么？', source: '医学影像科', readTime: '4分钟' },
  { id: 'h03', category: '健康生活', title: '体检发现脂肪肝，日常应该怎么做？', source: '消化内科', readTime: '6分钟' }
]

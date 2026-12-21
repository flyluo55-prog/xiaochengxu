export type MockScenarioKey =
  | 'normal'
  | 'unpaid'
  | 'payment-processing'
  | 'payment-failed'
  | 'new-report'
  | 'report-reviewing'
  | 'critical-report'
  | 'cancelled'
  | 'substitute-doctor'
  | 'sold-out'
  | 'appointment-processing'
  | 'appointment-failed'
  | 'refund'
  | 'refund-failed'
  | 'no-appointment'
  | 'physical-exam'

export type AppointmentState = 'normal' | 'stopped' | 'substitute' | 'sold-out' | 'processing' | 'failed'
export type PaymentState = 'normal' | 'processing' | 'failed'
export type ReportState = 'normal' | 'reviewing' | 'critical'
export type RefundState = 'normal' | 'failed'

export interface MockScenario {
  key: MockScenarioKey
  title: string
  description: string
  badge: string
  homeNotice: string
  primaryAction: string
  actionRoute: string
  appointmentState?: AppointmentState
  paymentState?: PaymentState
  reportState?: ReportState
  refundState?: RefundState
}

export const mockScenarios: MockScenario[] = [
  {
    key: 'normal',
    title: '今日正常就诊',
    description: '患者已有预约，显示候诊号、当前叫号和诊室位置。',
    badge: '候诊中',
    homeNotice: '心血管内科 · 王建国主任 · 09:30',
    primaryAction: '查看候诊',
    actionRoute: '/pages/queue/index',
    appointmentState: 'normal', paymentState: 'normal', reportState: 'normal', refundState: 'normal'
  },
  {
    key: 'unpaid',
    title: '存在待缴费用',
    description: '医生已开立检查检验项目，首页主动提醒患者缴费。',
    badge: '待缴费',
    homeNotice: '您有 1 笔门诊费用待支付，共 ¥168.50',
    primaryAction: '立即缴费',
    actionRoute: '/pages/payment/index',
    paymentState: 'normal'
  },
  {
    key: 'payment-processing',
    title: '支付结果确认中',
    description: '微信已返回支付结果，但医院结算系统仍在确认，页面禁止重复支付。',
    badge: '确认中',
    homeNotice: '¥168.50 已支付，医院正在确认结算结果，请勿重复支付',
    primaryAction: '查看支付',
    actionRoute: '/pages/payment/index',
    paymentState: 'processing'
  },
  {
    key: 'payment-failed',
    title: '支付失败',
    description: '模拟支付渠道失败，可重新发起支付且保留原订单。',
    badge: '支付失败',
    homeNotice: '门诊订单支付未完成，可重新支付',
    primaryAction: '重新支付',
    actionRoute: '/pages/payment/index',
    paymentState: 'failed'
  },
  {
    key: 'new-report',
    title: '新报告已完成',
    description: '检验结果审核完成，首页显示新报告提醒和异常项数量。',
    badge: '新报告',
    homeNotice: '血常规报告已完成，其中 2 项指标异常',
    primaryAction: '查看报告',
    actionRoute: '/pages/reports/index',
    reportState: 'normal'
  },
  {
    key: 'report-reviewing',
    title: '报告待审核',
    description: '检查已完成但报告医生尚未审核，患者只能查看进度。',
    badge: '待审核',
    homeNotice: '胸部CT已完成检查，报告正在审核中',
    primaryAction: '查看进度',
    actionRoute: '/pages/reports/index',
    reportState: 'reviewing'
  },
  {
    key: 'critical-report',
    title: '报告重点提醒',
    description: '模拟报告存在需要患者及时关注的结果，强调联系医生而不是自行诊断。',
    badge: '重点提醒',
    homeNotice: '您有一份报告需要及时关注，请按提示联系医生',
    primaryAction: '查看报告',
    actionRoute: '/pages/reports/index',
    reportState: 'critical'
  },
  {
    key: 'cancelled',
    title: '医生临时停诊',
    description: '模拟预约医生停诊，提示患者取消、改约或关注替诊安排。',
    badge: '停诊提醒',
    homeNotice: '王建国主任 9月6日上午门诊停诊，请及时改约',
    primaryAction: '查看预约',
    actionRoute: '/pages/appointments/index',
    appointmentState: 'stopped'
  },
  {
    key: 'substitute-doctor',
    title: '医生替诊',
    description: '原预约医生临时停诊，医院已安排同级别医生替诊，患者可接受或改约。',
    badge: '替诊安排',
    homeNotice: '原预约医生停诊，已安排李敏副主任医师替诊',
    primaryAction: '查看安排',
    actionRoute: '/pages/appointments/index',
    appointmentState: 'substitute'
  },
  {
    key: 'sold-out',
    title: '号源已满',
    description: '模拟热门专家号源售罄，引导患者选择其他日期或同科医生。',
    badge: '已满',
    homeNotice: '当前专家今日号源已满，可查看其他出诊日期',
    primaryAction: '重新选择',
    actionRoute: '/pages/registration/index',
    appointmentState: 'sold-out'
  },
  {
    key: 'appointment-processing',
    title: '预约确认中',
    description: '订单已提交但医院端仍在锁号，页面显示处理中并避免重复提交。',
    badge: '预约中',
    homeNotice: '预约正在确认号源，请勿重复提交',
    primaryAction: '查看进度',
    actionRoute: '/pages/registration/index',
    appointmentState: 'processing'
  },
  {
    key: 'appointment-failed',
    title: '预约失败',
    description: '模拟锁号失败或排班发生变化，保留患者选择并允许重新预约。',
    badge: '预约失败',
    homeNotice: '本次预约未成功，请重新选择可用号源',
    primaryAction: '重新预约',
    actionRoute: '/pages/registration/index',
    appointmentState: 'failed'
  },
  {
    key: 'refund',
    title: '退款处理中',
    description: '模拟门诊退费已审核，等待原支付渠道退款。',
    badge: '退款中',
    homeNotice: '¥78.50 退款已审核，正在退回原支付渠道',
    primaryAction: '查看进度',
    actionRoute: '/pages/refunds/index',
    refundState: 'normal'
  },
  {
    key: 'refund-failed',
    title: '退款异常',
    description: '模拟支付渠道退款失败，保留申请单并提示医院人工处理。',
    badge: '退款异常',
    homeNotice: '退款未成功到账，医院财务正在人工核查',
    primaryAction: '查看详情',
    actionRoute: '/pages/refunds/index',
    refundState: 'failed'
  },
  {
    key: 'no-appointment',
    title: '当前无预约',
    description: '没有就诊任务时首页减少无效卡片，突出预约和便民服务。',
    badge: '无待办',
    homeNotice: '近期暂无预约，可按科室或专家快速挂号',
    primaryAction: '预约挂号',
    actionRoute: '/pages/registration/index'
  },
  {
    key: 'physical-exam',
    title: '明日体检提醒',
    description: '模拟已预约体检，突出空腹要求、签到时间和体检地点。',
    badge: '体检提醒',
    homeNotice: '明日 08:00 健康管理中心体检，请保持空腹',
    primaryAction: '查看体检',
    actionRoute: '/pages/physical-exam/index'
  }
]

export function getMockScenario(): MockScenario {
  const saved = uni.getStorageSync('hospital-patient-mock-scenario') as MockScenarioKey | ''
  return mockScenarios.find(x => x.key === saved) ?? mockScenarios[0]
}

export function setMockScenario(key: MockScenarioKey) {
  uni.setStorageSync('hospital-patient-mock-scenario', key)
}

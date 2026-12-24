/**
 * 未开放功能统一提示与页面导航拦截。
 *
 * 当前保留的核心预约流程：
 * 登录、首页、就医服务目录、科室/医生搜索与详情、预约挂号、我的预约、个人中心。
 * 其他尚未接入真实业务系统的页面统一提示“功能未开放”。
 */
const unavailableRoutes = new Set([
  'pages/messages/index',
  'pages/patient-info/index',
  'pages/patients/index',
  'pages/queue/index',
  'pages/exam-booking/index',
  'pages/payment/index',
  'pages/refunds/index',
  'pages/invoices/index',
  'pages/prices/index',
  'pages/reports/index',
  'pages/medical-records/index',
  'pages/prescriptions/index',
  'pages/physical-exam/index',
  'pages/guide/index',
  'pages/health/index',
  'pages/help/index',
  'pages/accessibility/index',
  'pages/feedback/index',
  'pages/demo/index'
])

export function showFeatureNotOpen() {
  uni.showToast({
    title: '功能未开放',
    icon: 'none',
    duration: 2000
  })
}

function normalizeRoute(url?: string) {
  return (url ?? '').split('?')[0].replace(/^\/+/, '')
}

/**
 * 在导航发生前统一拦截未开放页面。
 * 覆盖 navigateTo、redirectTo、reLaunch 和 switchTab，
 * 防止从首页快捷入口、底部导航或其他页面绕过提示。
 */
export function registerFeatureNavigationGuard() {
  const interceptor = {
    invoke(options: { url?: string }) {
      const route = normalizeRoute(options?.url)
      if (!unavailableRoutes.has(route)) return

      showFeatureNotOpen()
      return false
    }
  }

  ;(['navigateTo', 'redirectTo', 'reLaunch', 'switchTab'] as const).forEach(api => {
    uni.addInterceptor(api, interceptor)
  })
}

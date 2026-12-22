/**
 * 未开放功能统一拦截。
 * 在页面导航发生前拦截，避免从首页、服务页、个人中心等其他入口绕过。
 */
const unavailableRoutes = new Set([
  'pages/messages/index',
  'pages/patients/index',
  'pages/patient-info/index',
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
  'pages/demo/index',
  'pages/profile/index'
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
 * 对所有常用页面导航 API 统一拦截，覆盖 navigateTo、redirectTo、
 * reLaunch 和 switchTab，确保未开放页面无法从其他入口直接进入。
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

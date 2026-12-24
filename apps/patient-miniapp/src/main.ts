
import { createSSRApp } from 'vue'
import App from './App.vue'

export function createApp() {
  const app = createSSRApp(App)

  // 将 UniApp 全局对象注册到 Vue 实例
  app.config.globalProperties.uni = uni

  return {
    app
  }
}

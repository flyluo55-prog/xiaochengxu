<script setup lang="ts">
import { computed, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import BottomNav from '../../components/BottomNav.vue'
import { todayAppointment } from '../../mock/data'
import { getPatientSession } from '../../api/patient'
import { getMockScenario } from '../../mock/scenarios'

const scenario = ref(getMockScenario())
const patientSession = ref(getPatientSession())
onShow(() => {
  patientSession.value = getPatientSession()
  if (!patientSession.value) { uni.reLaunch({ url: '/pages/patient-login/index' }); return }
  scenario.value = getMockScenario()
})

const primaryTask = computed(() => {
  if (scenario.value.key === 'normal') return { tone:'success', label:'今日就诊', title:`${todayAppointment.department} · ${todayAppointment.doctor}`, desc:`${todayAppointment.visitTime} · ${todayAppointment.location}`, action:'查看候诊', route:'/pages/queue/index' }
  if (['unpaid','payment-pending','payment-failed'].includes(scenario.value.key)) return { tone:'warning', label:scenario.value.badge, title:scenario.value.title, desc:scenario.value.homeNotice, action:scenario.value.primaryAction, route:scenario.value.actionRoute }
  if (['new-report','report-pending','critical-report'].includes(scenario.value.key)) return { tone:'info', label:scenario.value.badge, title:scenario.value.title, desc:scenario.value.homeNotice, action:scenario.value.primaryAction, route:scenario.value.actionRoute }
  if (['cancelled','substitute'].includes(scenario.value.key)) return { tone:'danger', label:scenario.value.badge, title:scenario.value.title, desc:scenario.value.homeNotice, action:scenario.value.primaryAction, route:scenario.value.actionRoute }
  if (scenario.value.key === 'physical-exam') return { tone:'success', label:'体检提醒', title:'明日健康体检', desc:scenario.value.homeNotice, action:'查看体检', route:'/pages/physical-exam/index' }
  return { tone:'neutral', label:'就医提醒', title:'近期暂无待办', desc:'需要就诊时，可直接预约挂号。', action:'去挂号', route:'/pages/registration/index' }
})

const mainActions = [
  { key:'registration', icon:'号', title:'预约挂号', sub:'预约门诊号源', route:'/pages/registration/index' },
  { key:'payment', icon:'缴', title:'门诊缴费', sub:'在线缴纳费用', route:'/pages/payment/index' },
  { key:'reports', icon:'报', title:'报告查询', sub:'检查检验结果', route:'/pages/reports/index' }
]

const services = [
  { key:'appointments', icon:'约', title:'我的预约', route:'/pages/appointments/index' },
  { key:'exam', icon:'检', title:'检查预约', route:'/pages/exam-booking/index' },
  { key:'invoice', icon:'票', title:'电子票据', route:'/pages/invoices/index' },
  { key:'physical', icon:'体', title:'健康体检', route:'/pages/physical-exam/index' },
  { key:'records', icon:'历', title:'门诊病历', route:'/pages/medical-records/index' },
  { key:'rx', icon:'药', title:'处方用药', route:'/pages/prescriptions/index' },
  { key:'guide', icon:'导', title:'院内导航', route:'/pages/guide/index' },
  { key:'more', icon:'全', title:'全部服务', route:'/pages/medical/index' }
]

function go(url:string){ uni.navigateTo({ url }) }
</script>

<template>
  <view class="page">
    <view class="hero">
      <view class="topbar">
        <view>
          <text class="hospital">宿迁市中心人民医院</text>
          <text class="hospital-sub">智慧医疗 · 患者服务</text>
        </view>
        <view class="msg-btn" @tap="go('/pages/messages/index')">消息</view>
      </view>

      <view class="patient-pill" @tap="go('/pages/profile/index')">
        <view class="avatar">{{ patientSession?.maskedPhoneNumber.slice(0,1) || '患' }}</view>
        <view class="patient-main">
          <text class="patient-label">当前患者</text>
          <text class="patient-name">{{ patientSession?.maskedPhoneNumber || '请登录' }}</text>
        </view>
        <text class="switch">个人中心 ›</text>
      </view>
    </view>

    <view class="body">
      <view class="search" @tap="go('/pages/search/index')">
        <text class="search-icon">⌕</text>
        <text class="search-text">搜索科室、医生、疾病方向</text>
        <text class="search-arrow">›</text>
      </view>

      <view class="main-actions">
        <view v-for="item in mainActions" :key="item.key" class="main-action" @tap="go(item.route)">
          <view class="main-icon">{{ item.icon }}</view>
          <text class="main-title">{{ item.title }}</text>
          <text class="main-sub">{{ item.sub }}</text>
        </view>
      </view>

      <view class="task" :class="`tone-${primaryTask.tone}`" @tap="go(primaryTask.route)">
        <view class="task-left">
          <text class="task-badge">{{ primaryTask.label }}</text>
          <text class="task-title">{{ primaryTask.title }}</text>
          <text class="task-desc">{{ primaryTask.desc }}</text>
        </view>
        <view class="task-right">
          <template v-if="scenario.key==='normal'">
            <text class="queue-label">当前叫号</text>
            <text class="queue-number">{{ todayAppointment.currentNumber }}</text>
            <text class="queue-ahead">前方 {{ todayAppointment.ahead }} 人</text>
          </template>
          <text class="task-action">{{ primaryTask.action }} ›</text>
        </view>
      </view>

      <view class="section-head">
        <text class="section-title">便捷服务</text>
        <text class="section-more" @tap="go('/pages/medical/index')">全部 ›</text>
      </view>
      <view class="service-card">
        <view v-for="item in services" :key="item.key" class="service-item" @tap="go(item.route)">
          <view class="service-icon">{{ item.icon }}</view>
          <text class="service-title">{{ item.title }}</text>
        </view>
      </view>

      <view class="guide-card" @tap="go('/pages/search/index')">
        <view class="guide-mark">?</view>
        <view class="guide-main">
          <text class="guide-title">不知道挂哪个科？</text>
          <text class="guide-sub">按症状、科室或医生快速查找</text>
        </view>
        <text class="guide-action">去搜索 ›</text>
      </view>

      <view class="notice-row">
        <text class="notice-label">医院公告</text>
        <text class="notice-text">门诊就诊请提前预约并按预约时段到院</text>
        <text class="notice-arrow">›</text>
      </view>
    </view>

    <BottomNav active="home" />
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f4f6f9;padding-bottom:26rpx}.hero{padding:78rpx 30rpx 62rpx;background:linear-gradient(145deg,#2476e8,#4b91ee);color:#fff;border-radius:0 0 34rpx 34rpx}.topbar,.patient-pill,.task,.section-head,.notice-row{display:flex;align-items:center;justify-content:space-between}.hospital{display:block;font-size:38rpx;font-weight:800;letter-spacing:1rpx}.hospital-sub{display:block;margin-top:5rpx;font-size:20rpx;opacity:.78}.msg-btn{padding:10rpx 16rpx;border-radius:999rpx;background:rgba(255,255,255,.14);font-size:20rpx}.patient-pill{margin-top:24rpx;padding:18rpx 20rpx;background:rgba(255,255,255,.13);border:1rpx solid rgba(255,255,255,.12);border-radius:22rpx}.avatar{width:58rpx;height:58rpx;border-radius:18rpx;background:rgba(255,255,255,.2);display:flex;align-items:center;justify-content:center;font-size:24rpx;font-weight:800}.patient-main{flex:1;margin-left:14rpx}.patient-label{display:block;font-size:17rpx;opacity:.76}.patient-name{display:block;margin-top:4rpx;font-size:24rpx;font-weight:700}.switch{font-size:20rpx;opacity:.92}.body{padding:0 24rpx 26rpx;margin-top:-28rpx}.search{height:68rpx;padding:0 20rpx;background:#fff;border-radius:20rpx;display:flex;align-items:center;box-shadow:0 8rpx 26rpx rgba(28,62,104,.07)}.search-icon{font-size:26rpx;color:#748191}.search-text{flex:1;margin-left:10rpx;color:#7d8793;font-size:21rpx}.search-arrow{font-size:27rpx;color:#b6bdc5}.main-actions{margin-top:16rpx;padding:22rpx 8rpx 20rpx;background:#fff;border-radius:24rpx;display:grid;grid-template-columns:repeat(3,1fr);box-shadow:0 8rpx 26rpx rgba(28,62,104,.04)}.main-action{display:flex;flex-direction:column;align-items:center;position:relative}.main-action+.main-action:before{content:'';position:absolute;left:0;top:8rpx;bottom:8rpx;width:1rpx;background:#edf0f4}.main-icon{width:66rpx;height:66rpx;border-radius:22rpx;background:linear-gradient(145deg,#edf5ff,#e3efff);color:#2777e8;display:flex;align-items:center;justify-content:center;font-size:28rpx;font-weight:800}.main-title{margin-top:10rpx;font-size:22rpx;font-weight:720;color:#1f2835}.main-sub{margin-top:4rpx;font-size:16rpx;color:#9aa2ac}.task{margin-top:16rpx;padding:20rpx 22rpx;background:#fff;border-radius:22rpx;border:1rpx solid #e9edf2}.task-left{flex:1;min-width:0}.task-badge{display:inline-block;padding:4rpx 10rpx;border-radius:9rpx;background:#eaf8ef;color:#159447;font-size:17rpx;font-weight:700}.task-title{display:block;margin-top:10rpx;font-size:24rpx;font-weight:760;color:#202936;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.task-desc{display:block;margin-top:5rpx;color:#8a939d;font-size:18rpx;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.task-right{margin-left:18rpx;text-align:right;min-width:120rpx}.queue-label{display:block;color:#9aa2ac;font-size:16rpx}.queue-number{display:block;margin-top:2rpx;color:#2476e8;font-size:28rpx;font-weight:800}.queue-ahead{display:block;margin-top:2rpx;color:#7f8994;font-size:16rpx}.task-action{display:block;margin-top:7rpx;color:#2476e8;font-size:18rpx}.tone-warning .task-badge{background:#fff4e8;color:#d96b11}.tone-danger .task-badge{background:#fff1ed;color:#e34c31}.tone-info .task-badge{background:#eef5ff;color:#2476e8}.tone-neutral .task-badge{background:#f1f3f6;color:#6f7985}.section-head{margin-top:26rpx;padding:0 2rpx}.section-title{font-size:27rpx;font-weight:760;color:#202936}.section-more{font-size:19rpx;color:#98a0aa}.service-card{margin-top:13rpx;padding:22rpx 8rpx 16rpx;background:#fff;border-radius:24rpx;display:grid;grid-template-columns:repeat(4,1fr);row-gap:24rpx;box-shadow:0 8rpx 26rpx rgba(28,62,104,.04)}.service-item{display:flex;flex-direction:column;align-items:center}.service-icon{width:58rpx;height:58rpx;border-radius:18rpx;background:#f0f5fc;color:#3679d5;display:flex;align-items:center;justify-content:center;font-size:23rpx;font-weight:760}.service-item:nth-child(2n) .service-icon{background:#eef8f5;color:#25896f}.service-item:nth-child(3n) .service-icon{background:#fff5ec;color:#cf7a2d}.service-title{margin-top:8rpx;font-size:19rpx;color:#313b47}.guide-card{margin-top:18rpx;padding:18rpx 20rpx;background:linear-gradient(135deg,#edf5ff,#f7faff);border-radius:22rpx;display:flex;align-items:center}.guide-mark{width:48rpx;height:48rpx;border-radius:16rpx;background:#2476e8;color:#fff;display:flex;align-items:center;justify-content:center;font-size:24rpx;font-weight:800}.guide-main{flex:1;margin-left:14rpx}.guide-title{display:block;font-size:21rpx;font-weight:720;color:#245c9e}.guide-sub{display:block;margin-top:3rpx;font-size:17rpx;color:#7890aa}.guide-action{font-size:18rpx;color:#2476e8}.notice-row{margin-top:18rpx;padding:17rpx 18rpx;background:#fff;border-radius:20rpx}.notice-label{padding:4rpx 8rpx;border-radius:8rpx;background:#fff1e8;color:#d46f24;font-size:16rpx}.notice-text{flex:1;margin:0 12rpx;color:#7b858f;font-size:17rpx;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.notice-arrow{color:#b7bec6;font-size:22rpx}
</style>

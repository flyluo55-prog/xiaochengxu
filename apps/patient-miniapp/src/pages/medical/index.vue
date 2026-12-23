<script setup lang="ts">
import { computed, ref } from 'vue'
import BottomNav from '../../components/BottomNav.vue'
import { showFeatureNotOpen } from '../../utils/feature'

type ServiceItem = {
  title: string
  route?: string
  status?: 'planned'
}

type ServiceGroup = {
  key: 'outpatient' | 'inpatient' | 'convenience' | 'query'
  title: string
  items: ServiceItem[]
}

const active = ref<ServiceGroup['key']>('outpatient')

const groups: ServiceGroup[] = [
  {
    key: 'outpatient',
    title: '门诊',
    items: [
      { title: '门急诊缴费', route: '/pages/payment/index' },
      { title: '排队查询', route: '/pages/queue/index' },
      { title: '预约挂号', route: '/pages/registration/index' },
      { title: '预约取号', route: '/pages/appointments/index' },
      { title: '线上复诊', status: 'planned' },
      { title: '健康咨询', status: 'planned' },
      { title: '门诊病历', route: '/pages/medical-records/index' },
      { title: '用药咨询', status: 'planned' },
      { title: '我的检查', route: '/pages/exam-booking/index' },
      { title: '我的检验', route: '/pages/reports/index' },
      { title: '胶片打印', status: 'planned' },
      { title: '外院处方', status: 'planned' },
      { title: '报告解读', route: '/pages/reports/index' },
      { title: '远程会诊', status: 'planned' },
      { title: '多学科会诊', status: 'planned' },
      { title: '全病程服务', status: 'planned' }
    ]
  },
  {
    key: 'inpatient',
    title: '住院',
    items: [
      { title: '出入院服务', status: 'planned' },
      { title: '离院带药', status: 'planned' },
      { title: '住院病案', status: 'planned' },
      { title: '住院预约', status: 'planned' },
      { title: '换药服务', status: 'planned' },
      { title: '日间手术', status: 'planned' }
    ]
  },
  {
    key: 'convenience',
    title: '便民',
    items: [
      { title: '病案寄送', status: 'planned' },
      { title: '代取代寄', status: 'planned' },
      { title: '风险评估', status: 'planned' },
      { title: '便利服务', route: '/pages/help/index' },
      { title: '满意度调查', route: '/pages/feedback/index' },
      { title: '健康体检', route: '/pages/physical-exam/index' },
      { title: '便捷寄送', status: 'planned' },
      { title: '电子医保码', status: 'planned' },
      { title: '电子锦旗', status: 'planned' },
      { title: '在线签名', status: 'planned' },
      { title: '临床招募', status: 'planned' },
      { title: '院内导航', route: '/pages/guide/index' }
    ]
  },
  {
    key: 'query',
    title: '查询',
    items: [
      { title: '检查报告', route: '/pages/reports/index' },
      { title: '检验报告', route: '/pages/reports/index' },
      { title: '我的处方', route: '/pages/prescriptions/index' },
      { title: '手术状态', status: 'planned' },
      { title: '康复治疗', status: 'planned' },
      { title: '药品目录', status: 'planned' },
      { title: '电子发票', route: '/pages/invoices/index' },
      { title: '药品说明书', status: 'planned' },
      { title: '医学知识', route: '/pages/health/index' },
      { title: '肿瘤放疗', status: 'planned' },
      { title: '医疗价格', route: '/pages/prices/index' },
      { title: '退费进度', route: '/pages/refunds/index' }
    ]
  }
]

const current = computed(() => groups.find(x => x.key === active.value) ?? groups[0])

function iconText(title:string) {
  const map: Record<string,string> = {
    '门急诊缴费':'¥','排队查询':'排','预约挂号':'挂','预约取号':'号','线上复诊':'诊','健康咨询':'咨','门诊病历':'历','用药咨询':'药',
    '我的检查':'检','我的检验':'验','胶片打印':'片','外院处方':'方','报告解读':'解','远程会诊':'会','多学科会诊':'联','全病程服务':'程',
    '出入院服务':'院','离院带药':'带','住院病案':'案','住院预约':'住','换药服务':'换','日间手术':'术',
    '病案寄送':'寄','代取代寄':'取','风险评估':'评','便利服务':'便','满意度调查':'满','健康体检':'体','便捷寄送':'送','电子医保码':'码','电子锦旗':'旗','在线签名':'签','临床招募':'招','院内导航':'导',
    '检查报告':'查','检验报告':'验','我的处方':'方','手术状态':'术','康复治疗':'康','药品目录':'药','电子发票':'票','药品说明书':'明','医学知识':'知','肿瘤放疗':'疗','医疗价格':'价','退费进度':'退'
  }
  return map[title] ?? title.slice(0,1)
}

function go(item: ServiceItem) {
  if (item.status === 'planned' || !item.route) {
    showFeatureNotOpen()
    return
  }
  uni.navigateTo({ url: item.route })
}
</script>

<template>
  <view class="page">
    <view class="header">
      <text class="title">就医服务</text>
      <text class="sub">按门诊、住院、便民、查询分类</text>
    </view>

    <view class="quick-row">
      <view class="quick quick-purple" @tap="uni.navigateTo({url:'/pages/exam-booking/index'})"><text class="quick-title">便捷开单</text><text class="quick-sub">检查检验预约</text></view>
      <view class="quick quick-green" @tap="uni.navigateTo({url:'/pages/prescriptions/index'})"><text class="quick-title">处方用药</text><text class="quick-sub">查看处方信息</text></view>
      <view class="quick quick-blue" @tap="uni.navigateTo({url:'/pages/physical-exam/index'})"><text class="quick-title">健康体检</text><text class="quick-sub">在线预约体检</text></view>
    </view>

    <view class="guide-banner" @tap="uni.navigateTo({url:'/pages/search/index'})">
      <view><text class="guide-title">就诊指引</text><text class="guide-sub">不知道挂哪个科？按症状、科室或医生查找</text></view>
      <text class="guide-arrow">›</text>
    </view>

    <view class="service-card">
      <view class="tabs">
        <view v-for="group in groups" :key="group.key" class="tab" :class="{active:active===group.key}" @tap="active=group.key">
          <text>{{ group.title }}</text><view class="underline"></view>
        </view>
      </view>

      <view class="grid">
        <view v-for="item in current.items" :key="item.title" class="service" @tap="go(item)">
          <view class="icon" :class="{planned:item.status==='planned'}">{{ iconText(item.title) }}</view>
          <text class="name">{{ item.title }}</text>
          <text v-if="item.status==='planned'" class="planned-tag">规划</text>
        </view>
      </view>
    </view>

    <view class="health-card">
      <view><text class="health-title">健康服务</text><text class="health-sub">体检、健康科普与便民服务统一入口</text></view>
      <text class="health-link" @tap="active='convenience'">查看 ›</text>
    </view>

    <BottomNav active="medical" />
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;padding-bottom:150rpx;background:#f5f7fa}.header{padding:78rpx 30rpx 26rpx;background:linear-gradient(180deg,#eef3ff 0%,#f5f7fa 100%)}.title{display:block;font-size:38rpx;font-weight:800;color:#1d2633}.sub{display:block;margin-top:6rpx;font-size:21rpx;color:#8993a0}.quick-row{display:grid;grid-template-columns:repeat(3,1fr);gap:12rpx;margin:0 24rpx 18rpx;padding:14rpx;background:#fff;border-radius:24rpx}.quick{min-height:116rpx;padding:18rpx 14rpx;border-radius:18rpx}.quick-purple{background:linear-gradient(135deg,#f1f0ff,#dfe3ff)}.quick-green{background:linear-gradient(135deg,#effcf7,#d7f5ea)}.quick-blue{background:linear-gradient(135deg,#eef9ff,#d9efff)}.quick-title{display:block;font-size:24rpx;font-weight:750;color:#27303c}.quick-sub{display:block;margin-top:7rpx;font-size:17rpx;color:#77818e}.guide-banner{margin:0 24rpx 18rpx;padding:22rpx 24rpx;border-radius:22rpx;background:#fff3e9;display:flex;align-items:center;justify-content:space-between}.guide-title{display:block;font-size:27rpx;font-weight:800;color:#ec6649}.guide-sub{display:block;margin-top:5rpx;font-size:18rpx;color:#9b786d}.guide-arrow{font-size:34rpx;color:#c8a79d}.service-card{margin:0 24rpx;background:#fff;border-radius:26rpx;overflow:hidden}.tabs{display:grid;grid-template-columns:repeat(4,1fr);padding:0 12rpx;border-bottom:1rpx solid #f0f2f5}.tab{position:relative;padding:24rpx 0 20rpx;text-align:center;font-size:25rpx;color:#606a77}.tab.active{font-weight:750;color:#202936}.underline{position:absolute;left:34%;right:34%;bottom:0;height:5rpx;border-radius:99rpx;background:transparent}.tab.active .underline{background:#6f87ff}.grid{display:grid;grid-template-columns:repeat(4,1fr);gap:28rpx 8rpx;padding:30rpx 14rpx 34rpx}.service{position:relative;display:flex;flex-direction:column;align-items:center;text-align:center;min-width:0}.icon{width:72rpx;height:72rpx;border-radius:22rpx;border:2rpx solid #303945;display:flex;align-items:center;justify-content:center;color:#5573f3;font-size:27rpx;font-weight:800;background:#fff}.icon.planned{border-color:#c9ced6;color:#a4abb5}.name{margin-top:11rpx;font-size:20rpx;color:#4f5965;line-height:1.35}.planned-tag{position:absolute;right:0;top:-8rpx;padding:2rpx 7rpx;border-radius:8rpx;background:#f1f2f4;color:#a0a6ae;font-size:14rpx}.health-card{margin:20rpx 24rpx 0;padding:24rpx;background:#fff;border-radius:24rpx;display:flex;align-items:center;justify-content:space-between}.health-title{display:block;font-size:27rpx;font-weight:750}.health-sub{display:block;margin-top:5rpx;color:#929aa5;font-size:18rpx}.health-link{color:#5e78ef;font-size:20rpx}
</style>

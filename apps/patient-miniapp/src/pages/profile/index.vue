<script setup lang="ts">
import { ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import BottomNav from '../../components/BottomNav.vue'
import { getPatientIdentity } from '../../api/patient'
const identity = ref(getPatientIdentity())
onShow(() => { identity.value = getPatientIdentity() })

const groups = [
  {
    title:'就医账户',
    items:[
      { icon:'人', title:'就诊人管理', sub:'本人及家属', route:'/pages/patients/index' },
      { icon:'约', title:'我的预约', sub:'预约、改约与取消', route:'/pages/appointments/index' },
      { icon:'缴', title:'我的缴费', sub:'费用及支付记录', route:'/pages/payment/index' },
      { icon:'报', title:'我的报告', sub:'检查、检验、体检', route:'/pages/reports/index' }
    ]
  },
  {
    title:'诊后服务',
    items:[
      { icon:'历', title:'门诊病历', sub:'历次就诊记录', route:'/pages/medical-records/index' },
      { icon:'药', title:'处方用药', sub:'处方与用药信息', route:'/pages/prescriptions/index' },
      { icon:'票', title:'电子票据', sub:'财政电子票据', route:'/pages/invoices/index' },
      { icon:'退', title:'退费进度', sub:'退费审核与退款状态', route:'/pages/refunds/index' }
    ]
  },
  {
    title:'便民服务',
    items:[
      { icon:'检', title:'体检服务', sub:'套餐、预约与报告', route:'/pages/physical-exam/index' },
      { icon:'价', title:'医疗服务价格', sub:'常用项目价格公示', route:'/pages/prices/index' },
      { icon:'导', title:'就诊导航', sub:'院区与楼层位置', route:'/pages/guide/index' },
      { icon:'问', title:'就诊指南', sub:'医院介绍与常见问题', route:'/pages/help/index' }
    ]
  },
  {
    title:'设置与帮助',
    items:[
      { icon:'关', title:'关怀与长辈模式', sub:'大字体与简洁入口', route:'/pages/accessibility/index' },
      { icon:'意', title:'意见反馈', sub:'建议与满意度', route:'/pages/feedback/index' },
      { icon:'演', title:'Mock 演示场景', sub:'切换待缴费、新报告、停诊等状态', route:'/pages/demo/index' },
      { icon:'隐', title:'隐私与协议', sub:'隐私政策 / 用户协议', route:'' }
    ]
  }
]

function go(route:string){
  if(!route) return uni.showToast({ title:'模型功能预留', icon:'none' })
  uni.navigateTo({ url:route })
}
</script>

<template>
  <view class="page">
    <view class="profile-head">
      <view class="top-row">
        <view class="identity-wrap">
          <view class="avatar">{{ identity.name.slice(0,1) || '患' }}</view>
          <view class="identity">
            <view class="name-row"><text class="name">{{ identity.name || '请填写姓名' }}</text></view>
            <text class="patient">免登录预约 · 本机患者信息</text>
          </view>
        </view>
        <text class="setting" @tap="uni.navigateTo({url:'/pages/patient-info/index'})">编辑</text>
      </view>

      <view class="account-card"><view><text class="account-label">患者标识</text><text class="account-value">本机自动生成</text></view><view><text class="account-label">使用方式</text><text class="account-value success">无需登录</text></view></view>
    </view>

    <view class="body">
      <view class="quick card">
        <view @tap="go('/pages/appointments/index')"><text class="q-num">1</text><text class="q-label">预约</text><text class="q-sub">今日待就诊</text></view>
        <view @tap="go('/pages/payment/index')"><text class="q-num warn">1</text><text class="q-label">待缴费</text><text class="q-sub">¥168.50</text></view>
        <view @tap="go('/pages/reports/index')"><text class="q-num">4</text><text class="q-label">报告</text><text class="q-sub">1份新报告</text></view>
        <view @tap="go('/pages/invoices/index')"><text class="q-num">2</text><text class="q-label">票据</text><text class="q-sub">可在线查看</text></view>
      </view>

      <view class="security card">
        <view class="shield">✓</view>
        <view><text class="security-title">账户与隐私保护</text><text class="security-sub">已启用实名核验、敏感信息脱敏与访问审计</text></view>
        <text class="arrow">›</text>
      </view>

      <view v-for="group in groups" :key="group.title" class="service-group">
        <text class="group-title">{{ group.title }}</text>
        <view class="card group-card">
          <view class="item" v-for="item in group.items" :key="item.title" @tap="go(item.route)">
            <view class="icon">{{ item.icon }}</view>
            <view class="left"><text class="item-title">{{ item.title }}</text><text class="item-sub">{{ item.sub }}</text></view>
            <text class="arrow">›</text>
          </view>
        </view>
      </view>

      <text class="version">患者服务 · 免登录预约模式</text>
    </view>
    <BottomNav active="profile" />
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa;padding-bottom:120rpx}.profile-head{padding:82rpx 30rpx 58rpx;background:linear-gradient(150deg,#1677ff,#68adff);color:#fff}.top-row{display:flex;justify-content:space-between;align-items:flex-start}.identity-wrap{display:flex;align-items:center;gap:22rpx}.avatar{width:112rpx;height:112rpx;border-radius:36rpx;background:rgba(255,255,255,.2);display:flex;align-items:center;justify-content:center;font-size:42rpx;font-weight:800}.identity{flex:1}.name-row{display:flex;align-items:center;gap:12rpx}.name{font-size:36rpx;font-weight:800}.verified{padding:4rpx 12rpx;border-radius:999rpx;background:rgba(255,255,255,.18);font-size:18rpx}.phone,.patient{display:block;margin-top:8rpx;font-size:20rpx;opacity:.88}.setting{font-size:21rpx;opacity:.9}.account-card{margin-top:30rpx;padding:20rpx 24rpx;background:rgba(255,255,255,.14);border-radius:22rpx;display:grid;grid-template-columns:1fr 1fr}.account-card>view+view{padding-left:24rpx;border-left:1rpx solid rgba(255,255,255,.18)}.account-label{display:block;font-size:18rpx;opacity:.72}.account-value{display:block;margin-top:5rpx;font-size:22rpx;font-weight:700}.success{color:#e9fff2}.body{padding:0 28rpx 24rpx;margin-top:-28rpx}.card{background:#fff;border-radius:28rpx;box-shadow:0 10rpx 30rpx rgba(32,60,92,.05)}.quick{display:grid;grid-template-columns:repeat(4,1fr);padding:24rpx 4rpx}.quick>view{text-align:center}.q-num{display:block;font-size:31rpx;font-weight:800;color:#17202c}.q-num.warn{color:#ff6b32}.q-label{display:block;margin-top:5rpx;font-size:21rpx;font-weight:650}.q-sub{display:block;margin-top:4rpx;font-size:17rpx;color:#959ca6}.security{margin-top:20rpx;padding:22rpx;display:flex;align-items:center;gap:16rpx}.shield{width:54rpx;height:54rpx;border-radius:18rpx;background:#eaf8ef;color:#159447;display:flex;align-items:center;justify-content:center;font-size:24rpx;font-weight:800}.security>view:nth-child(2){flex:1}.security-title{display:block;font-size:23rpx;font-weight:700}.security-sub{display:block;margin-top:5rpx;color:#87909c;font-size:18rpx}.service-group{margin-top:28rpx}.group-title{display:block;margin:0 4rpx 12rpx;font-size:24rpx;font-weight:750;color:#384350}.group-card{padding:0 22rpx}.item{min-height:104rpx;display:flex;align-items:center;gap:16rpx;border-bottom:1rpx solid #eef0f3}.item:last-child{border-bottom:0}.icon{width:58rpx;height:58rpx;border-radius:18rpx;background:#eef5ff;color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:20rpx;font-weight:750}.left{flex:1;display:flex;flex-direction:column}.item-title{font-size:24rpx;font-weight:680}.item-sub{margin-top:5rpx;font-size:18rpx;color:#9299a3}.arrow{font-size:34rpx;color:#c1c6cd}.version{display:block;margin:28rpx 0 0;text-align:center;color:#a0a7b0;font-size:17rpx}
</style>

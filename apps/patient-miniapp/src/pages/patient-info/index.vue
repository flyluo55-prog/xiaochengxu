<script setup lang="ts">
import { getPatientSession, clearPatientSession } from '../../api/patient'

const session = getPatientSession()
function logout() {
  clearPatientSession()
  uni.reLaunch({ url: '/pages/patient-login/index' })
}
</script>

<template>
  <view class="page">
    <view class="card">
      <text class="title">患者基本信息</text>
      <view class="item"><text>手机号码</text><strong>{{ session?.maskedPhoneNumber || '未识别' }}</strong></view>
      <view class="item"><text>患者姓名</text><strong>{{ session?.patientName || '预约时填写' }}</strong></view>
      <text class="notice">当前为开发演示模式，仅通过手机号识别患者，未验证号码归属。短信验证码接口已预留，正式使用前需要接入短信服务。</text>
      <button @tap="logout">退出并切换患者</button>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa;padding:30rpx}.card{padding:30rpx;background:#fff;border-radius:24rpx}.title{display:block;font-size:30rpx;font-weight:800;margin-bottom:24rpx}.item{display:flex;justify-content:space-between;gap:20rpx;padding:22rpx 0;border-bottom:1rpx solid #edf0f4;font-size:21rpx;color:#7d8794}.item strong{color:#263244}.notice{display:block;margin-top:24rpx;padding:18rpx;background:#fff7e8;color:#9b712d;border-radius:14rpx;font-size:19rpx;line-height:1.6}button{margin-top:28rpx;background:#1677ff;color:#fff;border-radius:16rpx}
</style>

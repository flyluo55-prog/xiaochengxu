<script setup lang="ts">
import { computed } from 'vue'
import { getPatientSession, clearPatientSession } from '../../api/patient'

const session = getPatientSession()
const genderText = computed(() => session?.gender === 1 ? '男' : session?.gender === 2 ? '女' : '未知')
function logout() {
  clearPatientSession()
  uni.reLaunch({ url: '/pages/patient-login/index' })
}
</script>

<template>
  <view class="page">
    <view class="card">
      <text class="title">患者身份信息</text>
      <view class="item"><text>身份证号码</text><strong>{{ session?.maskedIdentityNo || '未登录' }}</strong></view>
      <view class="item"><text>性别（由证件号码推算）</text><strong>{{ genderText }}</strong></view>
      <view class="item"><text>出生日期（由证件号码推算）</text><strong>{{ session?.birthDate || '-' }}</strong></view>
      <text class="notice">当前为开发阶段的身份证号识别，未核验操作者身份。请勿输入真实患者信息。</text>
      <button @tap="logout">退出并切换患者</button>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa;padding:30rpx}.card{padding:30rpx;background:#fff;border-radius:24rpx}.title{display:block;font-size:30rpx;font-weight:800;margin-bottom:24rpx}.item{display:flex;justify-content:space-between;gap:20rpx;padding:22rpx 0;border-bottom:1rpx solid #edf0f4;font-size:21rpx;color:#7d8794}.item strong{color:#263244}.notice{display:block;margin-top:24rpx;padding:18rpx;background:#fff7e8;color:#9b712d;border-radius:14rpx;font-size:19rpx;line-height:1.6}button{margin-top:28rpx;background:#1677ff;color:#fff;border-radius:16rpx}
</style>

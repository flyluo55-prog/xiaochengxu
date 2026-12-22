<script setup lang="ts">
import { ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import BottomNav from '../../components/BottomNav.vue'
import { clearPatientSession, getPatientSession } from '../../api/patient'

const identity = ref(getPatientSession())
onShow(() => {
  identity.value = getPatientSession()
  if (!identity.value) uni.reLaunch({ url: '/pages/patient-login/index' })
})

function logout() {
  clearPatientSession()
  uni.reLaunch({ url: '/pages/patient-login/index' })
}
function openAppointments() {
  uni.navigateTo({ url: '/pages/appointments/index' })
}
</script>

<template>
  <view class="page">
    <view class="profile-head">
      <view class="avatar">{{ identity?.maskedIdentityNo.slice(0,1) || '患' }}</view>
      <text class="name">{{ identity?.maskedIdentityNo || '未登录' }}</text>
      <text class="sub">医院预约服务 · 身份证号识别</text>
      <button class="edit-button" @tap="logout">退出登录</button>
    </view>

    <view class="body">
      <view class="identity-card" @tap="editName">
        <view>
          <text class="label">患者身份信息</text>
          <text class="value">{{ identity?.maskedIdentityNo || '未登录' }}</text>
          <text class="hint">身份证号识别，关闭小程序后需重新输入</text>
        </view>
        <text class="arrow">›</text>
      </view>

      <view class="identity-card" @tap="openAppointments">
        <view>
          <text class="label">我的预约</text>
          <text class="value">查看预约记录</text>
          <text class="hint">查看预约状态、就诊时间，也可以取消预约</text>
        </view>
        <text class="arrow">›</text>
      </view>

      <view class="notice">
        当前为开发演示模式，仅通过身份证号码识别患者，不能证明操作者是本人。正式上线前必须增加二次身份核验、会话令牌及患者数据访问控制。
      </view>
    </view>
    <BottomNav active="profile" />
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa;padding-bottom:120rpx}.profile-head{padding:76rpx 30rpx 56rpx;background:linear-gradient(150deg,#1677ff,#68adff);color:#fff;display:flex;align-items:center;flex-direction:column}.avatar{width:112rpx;height:112rpx;border-radius:36rpx;background:rgba(255,255,255,.2);display:flex;align-items:center;justify-content:center;font-size:42rpx;font-weight:800}.name{margin-top:18rpx;font-size:34rpx;font-weight:800}.sub{margin-top:8rpx;font-size:20rpx;opacity:.86}.edit-button{margin-top:24rpx;padding:0 32rpx;height:68rpx;line-height:68rpx;border-radius:999rpx;background:rgba(255,255,255,.18);color:#fff;font-size:21rpx}.body{padding:24rpx 28rpx}.identity-card{display:flex;align-items:center;justify-content:space-between;margin-bottom:18rpx;padding:26rpx;background:#fff;border-radius:24rpx}.label,.value,.hint{display:block}.label{font-size:20rpx;color:#8c96a3}.value{margin-top:8rpx;font-size:26rpx;font-weight:750;color:#263244}.hint{margin-top:7rpx;font-size:18rpx;color:#98a1ad}.arrow{font-size:36rpx;color:#b8c0ca}.notice{margin-top:24rpx;padding:22rpx;background:#fff8e8;border-radius:18rpx;color:#98702b;font-size:19rpx;line-height:1.65}
</style>

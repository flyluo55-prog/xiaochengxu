<script setup lang="ts">
import { ref } from 'vue'
import { faqs, hospitalInfo } from '../../mock/extended'

const opened = ref<string | null>('faq01')
function toggle(id:string){ opened.value = opened.value === id ? null : id }
</script>

<template>
  <view class="page">
    <view class="hospital-card">
      <text class="hospital-name">{{ hospitalInfo.name }}</text>
      <text class="level">{{ hospitalInfo.level }}</text>
      <text class="slogan">{{ hospitalInfo.slogan }}</text>
      <view class="info-row"><text>门诊时间</text><text>{{ hospitalInfo.outpatientHours }}</text></view>
      <view class="info-row"><text>急诊服务</text><text>{{ hospitalInfo.emergencyHours }}</text></view>
      <view class="info-row"><text>服务热线</text><text>{{ hospitalInfo.servicePhone }}</text></view>
    </view>

    <view class="body">
      <text class="section-title">院区信息</text>
      <view class="campuses">
        <view class="campus" v-for="item in hospitalInfo.campuses" :key="item.name">
          <text class="name">{{ item.name }}</text><text class="addr">{{ item.address }}</text><text class="services">{{ item.services }}</text>
        </view>
      </view>

      <text class="section-title">常见问题</text>
      <view class="faqs">
        <view class="faq" v-for="item in faqs" :key="item.id" @tap="toggle(item.id)">
          <view class="question"><view><text class="category">{{ item.category }}</text><text class="q">{{ item.question }}</text></view><text class="arrow">{{ opened===item.id?'⌃':'⌄' }}</text></view>
          <text v-if="opened===item.id" class="answer">{{ item.answer }}</text>
        </view>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.hospital-card{padding:40rpx 30rpx;background:linear-gradient(145deg,#1677ff,#62a8ff);color:#fff}.hospital-name{font-size:36rpx;font-weight:800}.level{margin-left:12rpx;padding:5rpx 12rpx;border-radius:999rpx;background:rgba(255,255,255,.18);font-size:18rpx}.slogan{display:block;margin:14rpx 0 24rpx;font-size:21rpx;opacity:.88}.info-row{display:flex;justify-content:space-between;padding:10rpx 0;font-size:20rpx;border-top:1rpx solid rgba(255,255,255,.12)}.body{padding:24rpx 28rpx}.section-title{display:block;margin:8rpx 0 16rpx;font-size:28rpx;font-weight:750}.campuses,.faqs{background:#fff;border-radius:28rpx;padding:0 24rpx}.campus,.faq{padding:22rpx 0;border-bottom:1rpx solid #eef0f3}.campus:last-child,.faq:last-child{border-bottom:0}.name{display:block;font-size:25rpx;font-weight:700}.addr{display:block;margin-top:6rpx;color:#737d89;font-size:20rpx}.services{display:block;margin-top:5rpx;color:#9aa1aa;font-size:18rpx}.faqs{margin-bottom:30rpx}.question{display:flex;justify-content:space-between;align-items:center;gap:16rpx}.question>view{flex:1}.category{display:block;color:#1677ff;font-size:18rpx}.q{display:block;margin-top:5rpx;font-size:23rpx;font-weight:650;line-height:1.5}.arrow{font-size:26rpx;color:#9ca3ad}.answer{display:block;margin-top:15rpx;padding:16rpx 18rpx;border-radius:18rpx;background:#f7f8fa;color:#626c78;font-size:20rpx;line-height:1.7}
</style>

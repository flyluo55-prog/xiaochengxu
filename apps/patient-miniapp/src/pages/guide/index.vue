<script setup lang="ts">
import { guideLocations } from '../../mock/data'
</script>

<template>
  <view class="page">
    <view class="hero">
      <text class="title">就诊导航</text>
      <text class="sub">院区位置、楼层分布与常用科室导航</text>
      <view class="search">搜索科室 / 检查地点</view>
    </view>
    <view class="body">
      <view class="quick">
        <view><text class="q-title">门诊楼</text><text class="q-sub">挂号 / 门诊 / 缴费</text></view>
        <view><text class="q-title">医技楼</text><text class="q-sub">CT / MRI / 超声</text></view>
        <view><text class="q-title">体检楼</text><text class="q-sub">健康管理中心</text></view>
      </view>

      <text class="section-title">常用位置</text>
      <view class="locations">
        <view class="location" v-for="item in guideLocations" :key="item.id">
          <view class="pin">⌖</view>
          <view class="main"><text class="name">{{ item.name }}</text><text class="addr">{{ item.location }}</text><text class="phone">{{ item.phone }}</text></view>
          <button class="nav" @tap="uni.showToast({title:'模拟院内导航',icon:'none'})">导航</button>
        </view>
      </view>

      <view class="help">
        <text class="section-title">到院提示</text>
        <text>建议预约患者提前 15-30 分钟到院。首次就诊请携带有效身份证件，医保患者按当地医保要求携带相关凭证。</text>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.hero{padding:46rpx 28rpx 58rpx;background:linear-gradient(145deg,#1677ff,#63a9ff);color:#fff}.title{display:block;font-size:38rpx;font-weight:800}.sub{display:block;margin-top:8rpx;font-size:22rpx;opacity:.88}.search{margin-top:26rpx;padding:20rpx 24rpx;border-radius:22rpx;background:rgba(255,255,255,.18);color:rgba(255,255,255,.88);font-size:21rpx}.body{padding:0 28rpx 30rpx}.quick{margin-top:-28rpx;padding:24rpx;background:#fff;border-radius:28rpx;display:grid;grid-template-columns:repeat(3,1fr);gap:8rpx;box-shadow:0 10rpx 30rpx rgba(28,60,100,.07)}.quick>view{text-align:center}.q-title{display:block;font-size:23rpx;font-weight:700}.q-sub{display:block;margin-top:6rpx;color:#929aa4;font-size:17rpx}.section-title{display:block;margin:30rpx 0 16rpx;font-size:28rpx;font-weight:750}.locations{padding:0 24rpx;background:#fff;border-radius:28rpx}.location{display:flex;align-items:center;gap:16rpx;padding:22rpx 0;border-bottom:1rpx solid #eef0f3}.location:last-child{border-bottom:0}.pin{width:62rpx;height:62rpx;border-radius:20rpx;background:#eef5ff;color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:28rpx}.main{flex:1}.name{display:block;font-size:25rpx;font-weight:700}.addr{display:block;margin-top:5rpx;color:#6f7985;font-size:20rpx}.phone{display:block;margin-top:4rpx;color:#9aa1aa;font-size:18rpx}.nav{margin:0;width:118rpx;height:58rpx;line-height:58rpx;border-radius:18rpx;background:#eef5ff;color:#1677ff;font-size:20rpx}.help{margin-top:24rpx;padding:4rpx 24rpx 24rpx;background:#fff;border-radius:28rpx}.help .section-title{margin-top:22rpx}.help text:last-child{display:block;color:#707a86;font-size:21rpx;line-height:1.7}
</style>

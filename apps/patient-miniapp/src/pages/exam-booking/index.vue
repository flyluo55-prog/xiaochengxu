<script setup lang="ts">
import { examBookings } from '../../mock/data'
</script>

<template>
  <view class="page">
    <view class="intro"><text class="title">检查预约</text><text class="sub">集中查看已预约的 CT、MRI、超声等检查安排</text></view>
    <view class="body">
      <view class="card" v-for="item in examBookings" :key="item.id">
        <view class="head"><text class="name">{{ item.name }}</text><text class="status">{{ item.status }}</text></view>
        <text class="dept">{{ item.department }}</text>
        <view class="time"><text class="date">{{ item.date }}</text><text>{{ item.time }}</text></view>
        <text class="location">{{ item.location }}</text>
        <view class="notice"><text>检查须知</text><text>{{ item.notice }}</text></view>
      </view>
      <button class="add" @tap="uni.showToast({title:'待接入医院检查预约能力',icon:'none'})">预约新的检查</button>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.intro{padding:36rpx 28rpx;background:#fff}.title{display:block;font-size:34rpx;font-weight:800}.sub{display:block;margin-top:8rpx;color:#89929e;font-size:21rpx}.body{padding:24rpx 28rpx}.card{margin-bottom:18rpx;padding:26rpx;background:#fff;border-radius:28rpx}.head,.time{display:flex;align-items:center;justify-content:space-between}.name{font-size:28rpx;font-weight:750}.status{padding:5rpx 12rpx;border-radius:10rpx;background:#eaf8ef;color:#159447;font-size:19rpx}.dept{display:block;margin-top:8rpx;color:#7d8692;font-size:21rpx}.time{margin-top:22rpx;padding:18rpx 0;border-top:1rpx solid #eef0f3;border-bottom:1rpx solid #eef0f3;font-size:25rpx;font-weight:700}.date{color:#1677ff}.location{display:block;margin-top:16rpx;font-size:22rpx}.notice{margin-top:18rpx;padding:18rpx;background:#fff8eb;border-radius:18rpx}.notice text:first-child{display:block;color:#c77713;font-size:20rpx;font-weight:700}.notice text:last-child{display:block;margin-top:6rpx;color:#7a6b57;font-size:20rpx;line-height:1.6}.add{height:78rpx;line-height:78rpx;border-radius:24rpx;background:#1677ff;color:#fff;font-size:24rpx}
</style>

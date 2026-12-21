<script setup lang="ts">
import { invoices } from '../../mock/data'
</script>

<template>
  <view class="page">
    <view class="intro"><text class="title">电子票据</text><text class="sub">查看门诊挂号及缴费相关电子票据</text></view>
    <view class="body">
      <view class="card" v-for="item in invoices" :key="item.id">
        <view class="head"><text class="type">{{ item.type }}</text><text class="status">{{ item.status }}</text></view>
        <text class="amount">¥{{ item.amount.toFixed(2) }}</text>
        <view class="row"><text>票据号码</text><text>{{ item.number }}</text></view>
        <view class="row"><text>开票日期</text><text>{{ item.date }}</text></view>
        <view class="actions"><button class="ghost" @tap="uni.showToast({title:'模拟查看票据',icon:'none'})">查看票据</button><button class="primary" @tap="uni.showToast({title:'模拟发送到邮箱',icon:'none'})">发送邮箱</button></view>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.intro{padding:34rpx 28rpx;background:#fff}.title{display:block;font-size:34rpx;font-weight:800}.sub{display:block;margin-top:8rpx;color:#89929e;font-size:21rpx}.body{padding:24rpx 28rpx}.card{margin-bottom:18rpx;padding:26rpx;background:#fff;border-radius:28rpx}.head,.row,.actions{display:flex;align-items:center;justify-content:space-between}.type{font-size:24rpx;font-weight:700}.status{padding:5rpx 12rpx;background:#eaf8ef;color:#159447;border-radius:10rpx;font-size:19rpx}.amount{display:block;margin:24rpx 0;font-size:42rpx;font-weight:850}.row{padding:9rpx 0;color:#7d8692;font-size:20rpx}.row text:last-child{color:#34404e}.actions{justify-content:flex-end;gap:14rpx;margin-top:20rpx;padding-top:18rpx;border-top:1rpx solid #eef0f3}.actions button{margin:0;width:180rpx;height:64rpx;line-height:64rpx;border-radius:20rpx;font-size:21rpx}.ghost{background:#fff;border:1rpx solid #dfe3e8;color:#5f6975}.primary{background:#1677ff;color:#fff}
</style>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { servicePrices } from '../../mock/extended'

const active = ref('全部')
const categories = ['全部','挂号','检验','检查','超声']
const visible = computed(() => active.value === '全部' ? servicePrices : servicePrices.filter(x => x.category === active.value))
</script>

<template>
  <view class="page">
    <view class="header"><text class="title">医疗服务价格</text><text class="sub">公开透明展示常用医疗服务项目参考价格</text></view>
    <scroll-view scroll-x class="tabs"><text v-for="item in categories" :key="item" :class="{active:active===item}" @tap="active=item">{{ item }}</text></scroll-view>
    <view class="body">
      <view class="notice">以下为产品模型模拟数据，正式上线后以医院价格公示和实际结算为准。</view>
      <view class="list">
        <view class="item" v-for="item in visible" :key="item.id">
          <view><text class="name">{{ item.name }}</text><text class="meta">{{ item.category }} · {{ item.unit }}</text></view>
          <text class="price">¥{{ item.price.toFixed(2) }}</text>
        </view>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.header{padding:36rpx 28rpx 28rpx;background:#fff}.title{display:block;font-size:34rpx;font-weight:800}.sub{display:block;margin-top:8rpx;color:#89929e;font-size:21rpx}.tabs{white-space:nowrap;padding:16rpx 22rpx;background:#fff;border-top:1rpx solid #f0f1f3}.tabs text{display:inline-block;margin-right:12rpx;padding:11rpx 22rpx;border-radius:999rpx;background:#f2f4f7;color:#6f7884;font-size:20rpx}.tabs text.active{background:#1677ff;color:#fff}.body{padding:22rpx 28rpx}.notice{padding:18rpx 20rpx;border-radius:18rpx;background:#fff8eb;color:#806d50;font-size:19rpx;line-height:1.55}.list{margin-top:18rpx;padding:0 24rpx;background:#fff;border-radius:28rpx}.item{display:flex;align-items:center;justify-content:space-between;padding:23rpx 0;border-bottom:1rpx solid #eef0f3}.item:last-child{border-bottom:0}.name{display:block;font-size:23rpx;font-weight:650}.meta{display:block;margin-top:6rpx;color:#969da7;font-size:18rpx}.price{font-size:25rpx;font-weight:750;color:#17212d}
</style>

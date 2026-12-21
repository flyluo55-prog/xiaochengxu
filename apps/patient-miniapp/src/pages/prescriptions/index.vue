<script setup lang="ts">
import { prescriptions } from '../../mock/data'
</script>

<template>
  <view class="page">
    <view class="tip">处方及用药信息为模拟展示，正式上线后需以医院处方系统数据为准。</view>
    <view class="body">
      <view class="card" v-for="rx in prescriptions" :key="rx.id">
        <view class="head"><view><text class="date">{{ rx.date }}</text><text class="dept">{{ rx.department }} · {{ rx.doctor }}</text></view><text class="status">{{ rx.status }}</text></view>
        <view class="medicines">
          <view v-for="(m,index) in rx.medicines" :key="m"><text class="index">{{ index+1 }}</text><text>{{ m }}</text></view>
        </view>
        <view class="footer"><text>用药请遵医嘱</text><text class="action">查看处方详情 ›</text></view>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.tip{padding:20rpx 28rpx;background:#fff8eb;color:#806d50;font-size:20rpx;line-height:1.55}.body{padding:24rpx 28rpx}.card{margin-bottom:18rpx;padding:26rpx;background:#fff;border-radius:28rpx}.head{display:flex;justify-content:space-between;align-items:flex-start}.date{display:block;font-size:26rpx;font-weight:750}.dept{display:block;margin-top:7rpx;color:#7f8894;font-size:20rpx}.status{padding:5rpx 12rpx;border-radius:10rpx;background:#eaf8ef;color:#159447;font-size:19rpx}.medicines{margin-top:22rpx;padding:12rpx 0;border-top:1rpx solid #eef0f3;border-bottom:1rpx solid #eef0f3}.medicines>view{display:flex;align-items:flex-start;gap:14rpx;padding:11rpx 0;color:#4e5967;font-size:22rpx;line-height:1.55}.index{width:36rpx;height:36rpx;border-radius:50%;background:#eef5ff;color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:18rpx;font-weight:700}.footer{display:flex;justify-content:space-between;margin-top:17rpx;color:#929aa4;font-size:19rpx}.action{color:#1677ff}
</style>

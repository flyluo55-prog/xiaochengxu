<script setup lang="ts">
import { ref } from 'vue'
const score=ref(5)
const content=ref('')
function submit(){uni.showToast({title:'感谢您的反馈',icon:'success'});content.value=''}
</script>

<template>
  <view class="page">
    <view class="header"><text class="title">意见反馈</text><text class="sub">您的建议将帮助我们持续优化患者服务体验</text></view>
    <view class="body">
      <view class="card">
        <text class="section-title">本次服务满意度</text>
        <view class="scores"><view v-for="n in 5" :key="n" :class="{active:score===n}" @tap="score=n">{{ n }}</view></view>
        <text class="hint">{{ score===5?'非常满意':score===4?'满意':score===3?'一般':'需要改进' }}</text>
      </view>
      <view class="card">
        <text class="section-title">您想反馈什么？</text>
        <textarea v-model="content" class="textarea" maxlength="500" placeholder="请输入您的建议、问题或表扬内容" />
        <text class="count">{{ content.length }}/500</text>
      </view>
      <view class="card options">
        <text class="section-title">常见反馈类型</text>
        <view class="tags"><text>预约挂号</text><text>缴费体验</text><text>报告查询</text><text>就医流程</text><text>服务态度</text><text>其他</text></view>
      </view>
      <button class="submit" @tap="submit">提交反馈</button>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.header{padding:38rpx 28rpx;background:#fff}.title{display:block;font-size:36rpx;font-weight:800}.sub{display:block;margin-top:8rpx;color:#89929e;font-size:21rpx}.body{padding:24rpx 28rpx}.card{margin-bottom:18rpx;padding:26rpx;background:#fff;border-radius:28rpx}.section-title{display:block;font-size:26rpx;font-weight:750}.scores{display:grid;grid-template-columns:repeat(5,1fr);gap:12rpx;margin-top:22rpx}.scores view{height:74rpx;border-radius:20rpx;background:#f2f4f7;color:#7c8591;display:flex;align-items:center;justify-content:center;font-size:24rpx;font-weight:700}.scores .active{background:#1677ff;color:#fff}.hint{display:block;margin-top:12rpx;text-align:center;color:#7e8793;font-size:20rpx}.textarea{width:100%;height:220rpx;margin-top:18rpx;padding:20rpx;background:#f7f8fa;border-radius:20rpx;font-size:22rpx;box-sizing:border-box}.count{display:block;margin-top:8rpx;text-align:right;color:#a0a7af;font-size:18rpx}.tags{display:flex;flex-wrap:wrap;gap:12rpx;margin-top:18rpx}.tags text{padding:10rpx 16rpx;border-radius:999rpx;background:#f2f4f7;color:#697380;font-size:20rpx}.submit{height:80rpx;line-height:80rpx;border-radius:24rpx;background:#1677ff;color:#fff;font-size:25rpx;font-weight:650}
</style>

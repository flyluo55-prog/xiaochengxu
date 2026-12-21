<script setup lang="ts">
import { healthArticles } from '../../mock/data'
const categories=['全部','慢病管理','检查须知','健康生活','妇幼健康','老年健康']
</script>

<template>
  <view class="page">
    <view class="header"><text class="title">健康科普</text><text class="sub">医院专业团队审核的健康内容</text></view>
    <scroll-view scroll-x class="cats"><view class="cat active">全部</view><view class="cat" v-for="c in categories.slice(1)" :key="c">{{ c }}</view></scroll-view>
    <view class="body">
      <view class="featured">
        <text class="tag">今日推荐</text>
        <text class="featured-title">科学管理血压，从每天正确测量开始</text>
        <text class="featured-sub">健康管理中心 · 医院审核内容</text>
      </view>
      <view class="article" v-for="item in healthArticles" :key="item.id" @tap="uni.showToast({title:'文章详情模型待扩展',icon:'none'})">
        <view class="thumb">{{ item.category.slice(0,1) }}</view>
        <view class="main"><text class="category">{{ item.category }}</text><text class="name">{{ item.title }}</text><text class="meta">{{ item.source }} · {{ item.readTime }}</text></view>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.header{padding:38rpx 28rpx 26rpx;background:#fff}.title{display:block;font-size:36rpx;font-weight:800}.sub{display:block;margin-top:7rpx;color:#89929e;font-size:21rpx}.cats{white-space:nowrap;padding:18rpx 20rpx;background:#fff;border-top:1rpx solid #f0f1f3}.cat{display:inline-block;margin-right:14rpx;padding:12rpx 22rpx;border-radius:999rpx;background:#f2f4f7;color:#68727f;font-size:21rpx}.cat.active{background:#1677ff;color:#fff}.body{padding:24rpx 28rpx}.featured{padding:30rpx;border-radius:30rpx;background:linear-gradient(145deg,#edf5ff,#dfeeff)}.tag{font-size:19rpx;color:#1677ff;font-weight:700}.featured-title{display:block;margin-top:12rpx;font-size:31rpx;font-weight:800;line-height:1.45}.featured-sub{display:block;margin-top:12rpx;color:#7c8794;font-size:20rpx}.article{display:flex;gap:18rpx;margin-top:18rpx;padding:24rpx;background:#fff;border-radius:26rpx}.thumb{width:104rpx;height:104rpx;border-radius:24rpx;background:#eef5ff;color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:34rpx;font-weight:800}.main{flex:1;min-width:0}.category{font-size:18rpx;color:#1677ff}.name{display:block;margin-top:7rpx;font-size:25rpx;font-weight:700;line-height:1.5}.meta{display:block;margin-top:9rpx;color:#949ca6;font-size:18rpx}
</style>

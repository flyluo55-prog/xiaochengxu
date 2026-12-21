<script setup lang="ts">
withDefaults(defineProps<{ rows?: number }>(), { rows: 3 })
</script>

<template>
  <view class="skeleton">
    <view class="hero"></view>
    <view v-for="i in rows" :key="i" class="row">
      <view class="avatar"></view>
      <view class="lines"><view class="line wide"></view><view class="line"></view></view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.skeleton{padding:24rpx}.hero,.row,.avatar,.line{background:linear-gradient(90deg,#f0f2f5 25%,#f7f8fa 37%,#f0f2f5 63%);background-size:400% 100%;animation:shimmer 1.4s ease infinite}.hero{height:150rpx;border-radius:28rpx}.row{margin-top:18rpx;padding:24rpx;border-radius:24rpx;display:flex;gap:18rpx}.avatar{width:76rpx;height:76rpx;border-radius:22rpx;flex:none}.lines{flex:1}.line{height:22rpx;border-radius:999rpx;margin-top:14rpx;width:68%}.wide{width:92%;margin-top:6rpx}@keyframes shimmer{0%{background-position:100% 0}100%{background-position:0 0}}
</style>

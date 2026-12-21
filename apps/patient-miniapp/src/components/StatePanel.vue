<script setup lang="ts">
withDefaults(defineProps<{
  title: string
  description?: string
  actionText?: string
  tone?: 'info' | 'success' | 'warning' | 'danger' | 'error' | 'neutral'
}>(), {
  description: '',
  actionText: '',
  tone: 'neutral'
})

const emit = defineEmits<{ action: [] }>()
</script>

<template>
  <view class="state" :class="`tone-${tone}`">
    <view class="mark">{{ tone === 'success' ? '✓' : tone === 'warning' ? '!' : (tone === 'danger' || tone === 'error') ? '×' : '·' }}</view>
    <view class="copy">
      <text class="title">{{ title }}</text>
      <text v-if="description" class="desc">{{ description }}</text>
    </view>
    <button v-if="actionText" class="action" @tap="emit('action')">{{ actionText }}</button>
  </view>
</template>

<style scoped lang="scss">
.state{display:flex;align-items:center;gap:18rpx;padding:24rpx;border-radius:24rpx;background:#fff;border:1rpx solid #edf0f4}.mark{width:58rpx;height:58rpx;border-radius:18rpx;display:flex;align-items:center;justify-content:center;background:#f1f4f8;color:#6d7785;font-size:30rpx;font-weight:800}.copy{flex:1;min-width:0}.title{display:block;font-size:25rpx;font-weight:750;color:#1b2430}.desc{display:block;margin-top:6rpx;font-size:20rpx;line-height:1.5;color:#7d8794}.action{margin:0;padding:0 20rpx;height:58rpx;line-height:58rpx;border-radius:18rpx;background:#1677ff;color:#fff;font-size:21rpx}.tone-success{background:#f5fbf7;border-color:#dff2e6}.tone-success .mark{background:#e5f6eb;color:#159447}.tone-warning{background:#fffaf0;border-color:#f7ead0}.tone-warning .mark{background:#fff0cd;color:#b87600}.tone-danger,.tone-error{background:#fff6f5;border-color:#f7dedb}.tone-danger .mark,.tone-error .mark{background:#ffe9e6;color:#d94a3a}.tone-info{background:#f5f9ff;border-color:#dceaff}.tone-info .mark{background:#e7f1ff;color:#1677ff}
</style>

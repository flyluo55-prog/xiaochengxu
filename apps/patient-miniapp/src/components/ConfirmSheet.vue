<script setup lang="ts">
withDefaults(defineProps<{
  visible: boolean
  title: string
  description?: string
  confirmText?: string
  cancelText?: string
  danger?: boolean
}>(), {
  description: '',
  confirmText: '确认',
  cancelText: '取消',
  danger: false
})

const emit = defineEmits<{ confirm: []; cancel: [] }>()
</script>

<template>
  <view v-if="visible" class="mask" @tap="emit('cancel')">
    <view class="sheet" @tap.stop>
      <view class="handle"></view>
      <text class="title">{{ title }}</text>
      <text v-if="description" class="desc">{{ description }}</text>
      <view class="actions">
        <button class="cancel" @tap="emit('cancel')">{{ cancelText }}</button>
        <button class="confirm" :class="{ danger }" @tap="emit('confirm')">{{ confirmText }}</button>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.mask{position:fixed;inset:0;z-index:999;background:rgba(15,23,42,.42);display:flex;align-items:flex-end}.sheet{width:100%;padding:18rpx 28rpx calc(28rpx + env(safe-area-inset-bottom));background:#fff;border-radius:32rpx 32rpx 0 0}.handle{width:72rpx;height:8rpx;border-radius:999rpx;background:#d8dde5;margin:0 auto 28rpx}.title{display:block;text-align:center;font-size:31rpx;font-weight:800;color:#18212f}.desc{display:block;margin:16rpx auto 0;max-width:620rpx;text-align:center;font-size:22rpx;line-height:1.7;color:#727c89}.actions{display:grid;grid-template-columns:1fr 1fr;gap:16rpx;margin-top:30rpx}.actions button{margin:0;height:80rpx;line-height:80rpx;border-radius:22rpx;font-size:25rpx;font-weight:700}.cancel{background:#f3f5f7;color:#5f6976}.confirm{background:#1677ff;color:#fff}.confirm.danger{background:#e34c31}
</style>

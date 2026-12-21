<script setup lang="ts">
const props = defineProps<{ active: 'home' | 'medical' | 'messages' | 'profile' }>()

const items = [
  { key: 'home', label: '首页', route: '/pages/home/index' },
  { key: 'medical', label: '就医', route: '/pages/medical/index' },
  { key: 'messages', label: '消息', route: '/pages/messages/index' },
  { key: 'profile', label: '我的', route: '/pages/profile/index' }
] as const

function go(route: string, key: string) {
  if (key === props.active) return
  uni.redirectTo({ url: route })
}
</script>

<template>
  <view class="nav-safe">
    <view class="nav">
      <view v-for="item in items" :key="item.key" class="nav-item" :class="{ active: item.key === active }" @tap="go(item.route, item.key)">
        <view class="nav-dot"></view>
        <text>{{ item.label }}</text>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.nav-safe { height: 132rpx; }
.nav { position: fixed; left: 0; right: 0; bottom: 0; z-index: 50; height: 112rpx; padding-bottom: env(safe-area-inset-bottom); display: flex; align-items: center; background: rgba(255,255,255,.98); border-top: 1rpx solid #edf0f3; }
.nav-item { flex: 1; display: flex; flex-direction: column; align-items: center; gap: 8rpx; color: #89919d; font-size: 22rpx; }
.nav-dot { width: 12rpx; height: 12rpx; border-radius: 50%; background: #c9ced6; }
.nav-item.active { color: #1677ff; font-weight: 600; }
.nav-item.active .nav-dot { width: 28rpx; border-radius: 8rpx; background: #1677ff; }
</style>

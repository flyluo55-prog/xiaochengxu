<script setup lang="ts">
import { ref } from 'vue'
import { accessibilityOptions } from '../../mock/extended'

const elderly = ref(false)
const highContrast = ref(false)
const reduceMotion = ref(false)

function toggle(key:string){
  if(key==='elderly') elderly.value=!elderly.value
  if(key==='highContrast') highContrast.value=!highContrast.value
  if(key==='reduceMotion') reduceMotion.value=!reduceMotion.value
}
</script>

<template>
  <view class="page" :class="{ elderly }">
    <view class="preview">
      <text class="title">关怀与无障碍</text>
      <text class="sub">为老年患者和阅读困难用户提供更清晰的使用方式</text>
      <view v-if="elderly" class="elder-preview">
        <button>预约挂号</button><button>门诊缴费</button><button>报告查询</button>
      </view>
    </view>
    <view class="body">
      <view class="card">
        <view class="item" v-for="item in accessibilityOptions" :key="item.key" @tap="toggle(item.key)">
          <view class="main"><text class="name">{{ item.title }}</text><text class="desc">{{ item.description }}</text></view>
          <view class="switch" :class="{on:(item.key==='elderly'&&elderly)||(item.key==='highContrast'&&highContrast)||(item.key==='reduceMotion'&&reduceMotion)}"><view></view></view>
        </view>
      </view>
      <view class="note">模型阶段只展示设置效果。正式版会将长辈模式应用到首页、挂号、缴费、报告等核心页面，并保留普通模式随时切换。</view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.preview{padding:42rpx 30rpx;background:#fff}.title{display:block;font-size:34rpx;font-weight:800}.sub{display:block;margin-top:9rpx;color:#7f8995;font-size:21rpx;line-height:1.55}.elder-preview{display:grid;grid-template-columns:1fr;gap:14rpx;margin-top:24rpx}.elder-preview button{margin:0;height:92rpx;line-height:92rpx;border-radius:22rpx;background:#1677ff;color:#fff;font-size:30rpx;font-weight:700}.body{padding:24rpx 28rpx}.card{padding:0 24rpx;background:#fff;border-radius:28rpx}.item{display:flex;align-items:center;gap:18rpx;padding:24rpx 0;border-bottom:1rpx solid #eef0f3}.item:last-child{border-bottom:0}.main{flex:1}.name{display:block;font-size:25rpx;font-weight:700}.desc{display:block;margin-top:7rpx;color:#8b94a0;font-size:19rpx;line-height:1.5}.switch{width:88rpx;height:50rpx;padding:5rpx;border-radius:999rpx;background:#dfe3e8}.switch view{width:40rpx;height:40rpx;border-radius:50%;background:#fff;box-shadow:0 2rpx 8rpx rgba(0,0,0,.12);transition:.2s}.switch.on{background:#1677ff}.switch.on view{transform:translateX(38rpx)}.note{margin-top:20rpx;padding:20rpx;background:#eef5ff;border-radius:20rpx;color:#60758d;font-size:20rpx;line-height:1.65}.elder .title{font-size:42rpx}.elder .sub{font-size:27rpx}.elder .name{font-size:31rpx}.elder .desc{font-size:24rpx}
</style>

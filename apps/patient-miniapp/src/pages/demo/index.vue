<script setup lang="ts">
import { ref } from 'vue'
import { getMockScenario, mockScenarios, setMockScenario, type MockScenarioKey } from '../../mock/scenarios'

const selected = ref<MockScenarioKey>(getMockScenario().key)

function choose(key: MockScenarioKey) {
  selected.value = key
  setMockScenario(key)
  uni.showToast({ title: '演示场景已切换', icon: 'success' })
}

function preview(route: string) {
  uni.navigateTo({ url: route })
}
</script>

<template>
  <view class="page">
    <view class="header">
      <text class="title">Mock 演示场景</text>
      <text class="sub">仅用于产品模型阶段。切换患者状态，查看不同业务场景下的页面与提示。</text>
    </view>
    <view class="body">
      <view v-for="item in mockScenarios" :key="item.key" class="scenario" :class="{ active: selected===item.key }" @tap="choose(item.key)">
        <view class="head">
          <view><text class="name">{{ item.title }}</text><text class="badge">{{ item.badge }}</text></view>
          <view class="radio">{{ selected===item.key?'✓':'' }}</view>
        </view>
        <text class="desc">{{ item.description }}</text>
        <view class="preview">
          <text class="notice">{{ item.homeNotice }}</text>
          <button @tap.stop="preview(item.actionRoute)">{{ item.primaryAction }}</button>
        </view>
      </view>
      <view class="note">后续对接真实接口后，本页面会从正式构建中移除；首页状态将由 HIS/LIS/PACS/支付等真实数据自动驱动。</view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.header{padding:38rpx 28rpx;background:#fff}.title{display:block;font-size:35rpx;font-weight:800}.sub{display:block;margin-top:9rpx;color:#7f8995;font-size:21rpx;line-height:1.6}.body{padding:24rpx 28rpx}.scenario{margin-bottom:18rpx;padding:24rpx;background:#fff;border:2rpx solid transparent;border-radius:28rpx;box-shadow:0 8rpx 28rpx rgba(30,60,90,.05)}.scenario.active{border-color:#1677ff;background:#f8fbff}.head{display:flex;align-items:center;justify-content:space-between}.head>view:first-child{display:flex;align-items:center;gap:12rpx}.name{font-size:26rpx;font-weight:750}.badge{padding:5rpx 11rpx;border-radius:10rpx;background:#eef5ff;color:#1677ff;font-size:18rpx}.radio{width:40rpx;height:40rpx;border-radius:50%;border:2rpx solid #d8dde4;color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:20rpx;font-weight:800}.active .radio{border-color:#1677ff;background:#eef5ff}.desc{display:block;margin-top:12rpx;color:#7a8490;font-size:20rpx;line-height:1.6}.preview{margin-top:18rpx;padding:18rpx;background:#f6f8fa;border-radius:20rpx;display:flex;align-items:center;gap:16rpx}.notice{flex:1;color:#465361;font-size:20rpx;line-height:1.5}.preview button{margin:0;width:150rpx;height:58rpx;line-height:58rpx;border-radius:18rpx;background:#1677ff;color:#fff;font-size:20rpx}.note{padding:20rpx;border-radius:20rpx;background:#fff8eb;color:#806d50;font-size:19rpx;line-height:1.65}
</style>

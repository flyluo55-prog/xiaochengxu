<script setup lang="ts">
import { computed } from 'vue'
import { refundRecords } from '../../mock/extended'
import { getMockScenario } from '../../mock/scenarios'
import StatePanel from '../../components/StatePanel.vue'

const scenario = getMockScenario()
const failed = computed(() => scenario.refundState === 'failed')
</script>

<template>
  <view class="page">
    <view class="header"><text class="title">退费进度</text><text class="sub">查看门诊退费与原支付渠道退款状态</text></view>
    <view class="body">
      <StatePanel v-if="failed" tone="error" title="退款暂未到账" description="医院已保留退费申请，当前正在核对原支付订单和退款渠道。无需重复提交退费申请。" />
      <view class="card" v-for="item in refundRecords" :key="item.id">
        <view class="head"><view><text class="type">{{ item.businessType }}</text><text class="time">申请时间 {{ item.applyTime }}</text></view><text class="status" :class="{ failed }">{{ failed ? '人工核查中' : item.status }}</text></view>
        <view class="amount-row"><text>退款金额</text><text class="amount">¥{{ item.amount.toFixed(2) }}</text></view>
        <text class="order">原订单：{{ item.originalOrder }}</text>
        <view class="timeline">
          <view class="step" v-for="(step,index) in item.progress" :key="step.title">
            <view class="dot" :class="{ done: failed ? index < item.progress.length-1 : step.done, error: failed && index===item.progress.length-1 }">{{ failed && index===item.progress.length-1 ? '!' : (step.done ? '✓' : '') }}</view>
            <view class="step-main"><text class="step-title">{{ failed && index===item.progress.length-1 ? '退款渠道返回异常' : step.title }}</text><text class="step-time">{{ failed && index===item.progress.length-1 ? '医院财务正在人工核查，请勿重复申请' : step.time }}</text></view>
          </view>
        </view>
        <view class="tip">正式接入后，退款状态将同时核对医院结算状态和微信支付退款状态。</view>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.header{padding:36rpx 28rpx;background:#fff}.title{display:block;font-size:34rpx;font-weight:800}.sub{display:block;margin-top:8rpx;color:#89929e;font-size:21rpx}.body{padding:24rpx 28rpx}.card{margin-top:18rpx;padding:26rpx;background:#fff;border-radius:28rpx}.head,.amount-row{display:flex;justify-content:space-between;align-items:flex-start}.type{display:block;font-size:27rpx;font-weight:750}.time{display:block;margin-top:6rpx;color:#929aa4;font-size:18rpx}.status{padding:6rpx 12rpx;border-radius:10rpx;background:#fff4e8;color:#d96b11;font-size:19rpx}.status.failed{background:#fff0ed;color:#d94f32}.amount-row{align-items:center;margin-top:24rpx;padding:18rpx 0;border-top:1rpx solid #eef0f3;border-bottom:1rpx solid #eef0f3;font-size:21rpx}.amount{font-size:34rpx;font-weight:800;color:#ff5a36}.order{display:block;margin-top:14rpx;color:#8c95a0;font-size:19rpx}.timeline{margin-top:24rpx}.step{display:flex;gap:18rpx;position:relative;padding-bottom:26rpx}.step:not(:last-child)::after{content:'';position:absolute;left:20rpx;top:40rpx;bottom:0;width:2rpx;background:#e3e7ec}.dot{z-index:1;width:42rpx;height:42rpx;border-radius:50%;background:#eef1f4;color:#fff;display:flex;align-items:center;justify-content:center;font-size:18rpx}.dot.done{background:#1677ff}.dot.error{background:#e45734}.step-main{flex:1}.step-title{display:block;font-size:23rpx;font-weight:650}.step-time{display:block;margin-top:5rpx;color:#969da7;font-size:18rpx}.tip{padding:18rpx;background:#f7f8fa;border-radius:18rpx;color:#7b8490;font-size:19rpx;line-height:1.6}
</style>

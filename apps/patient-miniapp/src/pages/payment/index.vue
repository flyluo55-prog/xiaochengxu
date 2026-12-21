<script setup lang="ts">
import { computed, ref } from 'vue'
import { paymentHistory, unpaidOrders } from '../../mock/data'
import { getMockScenario } from '../../mock/scenarios'
import StatePanel from '../../components/StatePanel.vue'
import ConfirmSheet from '../../components/ConfirmSheet.vue'

const paid = ref(false)
const confirmVisible = ref(false)
const scenario = getMockScenario()
const paymentState = computed(() => scenario.paymentState ?? 'normal')
const isProcessing = computed(() => paymentState.value === 'processing')
const isFailed = computed(() => paymentState.value === 'failed')
const totalAmount = computed(() => unpaidOrders.reduce((sum,o)=>sum+o.amount,0))

function requestPay(){
  if (isProcessing.value) return
  if (isFailed.value) return pay()
  confirmVisible.value = true
}
function pay(){
  confirmVisible.value = false
  if (isProcessing.value) return
  if (isFailed.value) {
    uni.showToast({ title:'已重新发起模拟支付', icon:'none' })
    return
  }
  paid.value=true
  uni.showModal({ title:'支付成功', content:'模拟支付已完成。正式接入后将等待微信支付回调和 HIS 结算确认后再更新最终状态。', showCancel:false })
}
</script>

<template>
  <view class="page">
    <view class="patient"><text class="label">当前就诊人</text><text class="name">张三 · 本人</text></view>
    <view class="body">
      <StatePanel v-if="isProcessing" tone="info" title="支付结果确认中" description="支付渠道已返回成功结果，医院结算系统正在确认。为避免重复扣款，当前订单暂不可再次支付。" />
      <StatePanel v-if="isFailed" tone="error" title="本次支付未完成" description="订单仍然保留，可重新发起支付。正式接入后将根据支付渠道错误码给出更准确提示。" />

      <text class="section-title">待缴费用</text>
      <view v-if="!paid" class="order" v-for="order in unpaidOrders" :key="order.id">
        <view class="order-head"><view><text class="dept">{{ order.department }}</text><text class="meta">{{ order.visitDate }} · {{ order.doctor }}</text></view><text class="status" :class="{ processing:isProcessing, failed:isFailed }">{{ isProcessing ? '结算确认中' : isFailed ? '支付失败' : order.status }}</text></view>
        <view class="items"><view v-for="item in order.items" :key="item.name"><text>{{ item.name }} · {{ item.category }}</text><text>¥{{ item.amount.toFixed(2) }}</text></view></view>
        <view class="total"><text>合计</text><text class="amount">¥{{ order.amount.toFixed(2) }}</text></view>
        <button class="pay" :class="{ disabled:isProcessing }" :disabled="isProcessing" @tap="requestPay">{{ isProcessing ? '等待医院确认' : isFailed ? '重新支付' : '确认并支付' }}</button>
        <text v-if="isProcessing" class="safe-tip">请勿重复付款，系统确认后会自动更新订单状态。</text>
      </view>
      <view v-else class="empty"><view class="ok">✓</view><text>支付已完成</text><text class="empty-sub">可在缴费记录和电子票据中查看后续结果</text></view>

      <text class="section-title history-title">缴费记录</text>
      <view class="history"><view class="history-item" v-for="item in paymentHistory" :key="item.id"><view><text class="h-title">{{ item.title }}</text><text class="h-date">{{ item.date }}</text></view><view class="h-right"><text class="h-amount">¥{{ item.amount.toFixed(2) }}</text><text class="h-status">{{ item.status }}</text></view></view></view>
    </view>
    <ConfirmSheet :visible="confirmVisible" title="确认支付门诊费用？" :description="`本次共需支付 ¥${totalAmount.toFixed(2)}。支付前请确认就诊人和费用项目无误。`" confirm-text="确认支付" @cancel="confirmVisible=false" @confirm="pay" />
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.patient{padding:22rpx 28rpx;background:#fff}.label{display:block;font-size:19rpx;color:#929aa5}.name{display:block;margin-top:4rpx;font-size:26rpx;font-weight:700}.body{padding:26rpx 28rpx}.section-title{display:block;margin:24rpx 0 16rpx;font-size:28rpx;font-weight:750}.order,.history,.empty{background:#fff;border-radius:28rpx;box-shadow:0 8rpx 28rpx rgba(30,60,90,.05)}.order{padding:26rpx}.order-head,.total,.items>view,.history-item{display:flex;justify-content:space-between;align-items:center}.dept{display:block;font-size:27rpx;font-weight:750}.meta{display:block;margin-top:7rpx;color:#8b94a0;font-size:20rpx}.status{padding:6rpx 12rpx;background:#fff4e8;color:#d96b11;border-radius:10rpx;font-size:19rpx}.status.processing{background:#eef5ff;color:#1677ff}.status.failed{background:#fff0ed;color:#d94f32}.items{margin-top:22rpx;padding:18rpx 0;border-top:1rpx solid #edf0f3;border-bottom:1rpx solid #edf0f3}.items>view{padding:10rpx 0;font-size:21rpx;color:#5f6874}.total{padding-top:18rpx;font-size:22rpx}.amount{font-size:32rpx;font-weight:800;color:#ff5a36}.pay{margin-top:22rpx;height:76rpx;line-height:76rpx;border-radius:22rpx;background:#1677ff;color:#fff;font-size:25rpx;font-weight:650}.pay.disabled{background:#c9d2de;color:#fff}.safe-tip{display:block;margin-top:12rpx;text-align:center;color:#8d96a1;font-size:19rpx}.empty{padding:52rpx;text-align:center;color:#5d6672;font-size:25rpx}.ok{margin:0 auto 18rpx;width:72rpx;height:72rpx;border-radius:50%;background:#e9f8ef;color:#18a05b;display:flex;align-items:center;justify-content:center;font-size:34rpx;font-weight:800}.empty-sub{display:block;margin-top:8rpx;color:#9ba2ab;font-size:20rpx}.history-title{margin-top:32rpx}.history{padding:0 24rpx}.history-item{padding:22rpx 0;border-bottom:1rpx solid #eef0f3}.history-item:last-child{border-bottom:0}.h-title{display:block;font-size:24rpx;font-weight:650}.h-date{display:block;margin-top:6rpx;color:#969da7;font-size:19rpx}.h-right{text-align:right}.h-amount{display:block;font-size:24rpx;font-weight:700}.h-status{display:block;margin-top:5rpx;color:#169652;font-size:18rpx}
</style>

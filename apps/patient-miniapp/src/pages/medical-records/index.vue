<script setup lang="ts">
import { ref } from 'vue'
import { medicalRecords } from '../../mock/data'
const selected=ref<string|null>(null)
</script>

<template>
  <view class="page">
    <view class="tip">门诊病历仅供患者本人或已授权就诊人查看。当前为模拟展示。</view>
    <view class="body" v-if="!selected">
      <view class="card" v-for="r in medicalRecords" :key="r.id" @tap="selected=r.id">
        <view class="head"><text class="date">{{ r.date }}</text><text class="view">查看 ›</text></view>
        <text class="dept">{{ r.department }}</text><text class="doctor">{{ r.doctor }}</text>
        <text class="diagnosis">诊断：{{ r.diagnosis }}</text>
      </view>
    </view>
    <view class="body" v-else>
      <view class="back" @tap="selected=null">‹ 返回病历列表</view>
      <view class="detail" v-for="r in medicalRecords.filter(x=>x.id===selected)" :key="r.id">
        <text class="detail-title">{{ r.department }} 门诊病历</text><text class="meta">{{ r.date }} · {{ r.doctor }}</text>
        <view class="section"><text class="label">主诉</text><text class="text">{{ r.chiefComplaint }}</text></view>
        <view class="section"><text class="label">现病史</text><text class="text">{{ r.presentIllness }}</text></view>
        <view class="section"><text class="label">诊断</text><text class="text strong">{{ r.diagnosis }}</text></view>
        <view class="section"><text class="label">处置</text><text class="text">{{ r.treatment }}</text></view>
        <view class="section"><text class="label">医嘱</text><text class="text">{{ r.advice }}</text></view>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.tip{padding:20rpx 28rpx;background:#eef5ff;color:#58708c;font-size:20rpx;line-height:1.55}.body{padding:24rpx 28rpx}.card,.detail{margin-bottom:18rpx;padding:26rpx;background:#fff;border-radius:28rpx}.head{display:flex;justify-content:space-between}.date{font-size:21rpx;color:#89929e}.view,.back{font-size:21rpx;color:#1677ff}.dept{display:block;margin-top:16rpx;font-size:28rpx;font-weight:750}.doctor{display:block;margin-top:6rpx;color:#737d89;font-size:21rpx}.diagnosis{display:block;margin-top:18rpx;padding-top:16rpx;border-top:1rpx solid #eef0f3;font-size:22rpx;color:#53606e}.back{margin-bottom:18rpx}.detail-title{display:block;font-size:31rpx;font-weight:800}.meta{display:block;margin-top:7rpx;color:#8d96a1;font-size:20rpx}.section{margin-top:26rpx}.label{display:block;font-size:22rpx;font-weight:750;color:#2b3745}.text{display:block;margin-top:9rpx;font-size:22rpx;line-height:1.75;color:#5e6874}.strong{font-weight:700;color:#18212c}
</style>

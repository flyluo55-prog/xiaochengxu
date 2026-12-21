<script setup lang="ts">
import { todayAppointment } from '../../mock/data'
</script>

<template>
  <view class="page">
    <view class="hero">
      <text class="label">当前候诊</text>
      <text class="number">{{ todayAppointment.queueNumber }}</text>
      <text class="doctor">{{ todayAppointment.department }} · {{ todayAppointment.doctor }}</text>
      <text class="location">{{ todayAppointment.location }}</text>
    </view>
    <view class="body">
      <view class="queue-card">
        <view><text class="small">当前叫号</text><text class="big blue">{{ todayAppointment.currentNumber }}</text></view>
        <view><text class="small">前方人数</text><text class="big">{{ todayAppointment.ahead }}</text></view>
      </view>
      <view class="notice">
        <text class="title">候诊提示</text>
        <text>请在预计就诊时间前 15 分钟到达诊区候诊。叫号进度为模拟展示，正式上线后以医院排队叫号系统为准。</text>
      </view>
      <view class="timeline">
        <text class="title">就诊流程</text>
        <view class="step done"><view class="dot">✓</view><view><text>预约成功</text><text class="sub">已完成挂号</text></view></view>
        <view class="step current"><view class="dot">2</view><view><text>候诊中</text><text class="sub">当前前方 {{ todayAppointment.ahead }} 人</text></view></view>
        <view class="step"><view class="dot">3</view><view><text>医生接诊</text><text class="sub">请留意现场叫号</text></view></view>
        <view class="step"><view class="dot">4</view><view><text>检查 / 缴费</text><text class="sub">完成诊疗后按医嘱办理</text></view></view>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.hero{padding:64rpx 28rpx 82rpx;text-align:center;background:linear-gradient(145deg,#1677ff,#5fa7ff);color:#fff}.label{display:block;font-size:21rpx;opacity:.85}.number{display:block;margin-top:10rpx;font-size:72rpx;font-weight:850;letter-spacing:4rpx}.doctor{display:block;margin-top:12rpx;font-size:27rpx;font-weight:650}.location{display:block;margin-top:7rpx;font-size:21rpx;opacity:.85}.body{padding:0 28rpx 30rpx;margin-top:-34rpx}.queue-card{display:grid;grid-template-columns:1fr 1fr;padding:28rpx;background:#fff;border-radius:30rpx;box-shadow:0 12rpx 30rpx rgba(24,60,100,.08)}.queue-card>view{text-align:center}.queue-card>view+view{border-left:1rpx solid #edf0f3}.small{display:block;color:#8c95a1;font-size:19rpx}.big{display:block;margin-top:6rpx;font-size:42rpx;font-weight:850}.blue{color:#1677ff}.notice,.timeline{margin-top:22rpx;padding:26rpx;background:#fff;border-radius:28rpx}.title{display:block;font-size:27rpx;font-weight:750}.notice text:last-child{display:block;margin-top:10rpx;color:#737d89;font-size:21rpx;line-height:1.7}.step{display:flex;gap:18rpx;padding:20rpx 0;border-bottom:1rpx solid #eef0f3;color:#747d89}.step:last-child{border-bottom:0}.dot{width:44rpx;height:44rpx;border-radius:50%;background:#eef1f4;color:#9098a3;display:flex;align-items:center;justify-content:center;font-size:19rpx;font-weight:750}.step.done .dot,.step.current .dot{background:#eaf2ff;color:#1677ff}.step.current{color:#16202c;font-weight:700}.step text{font-size:23rpx}.sub{display:block;margin-top:5rpx;color:#969da7;font-size:19rpx;font-weight:400}
</style>

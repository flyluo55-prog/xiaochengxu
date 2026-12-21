<script setup lang="ts">
import { computed, ref } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { doctors, departments, schedules } from '../../mock/data'
import StatePanel from '../../components/StatePanel.vue'

const doctorId = ref(doctors[0].id)
onLoad((options) => { if (options?.id && doctors.some(x => x.id === options.id)) doctorId.value = options.id })

const doctor = computed(() => doctors.find(x => x.id === doctorId.value) || doctors[0])
const department = computed(() => departments.find(x => x.id === doctor.value.departmentId))
const doctorSchedules = computed(() => schedules.filter(x => x.doctorId === doctor.value.id))

function book(){ uni.navigateTo({ url:`/pages/registration/index?doctorId=${doctor.value.id}` }) }
</script>

<template>
  <view class="page">
    <view class="hero">
      <view class="avatar">{{ doctor.name.slice(0,1) }}</view>
      <view class="identity">
        <view><text class="name">{{ doctor.name }}</text><text class="level">{{ doctor.title }}</text></view>
        <text class="department">{{ department?.name }}</text>
        <text class="meta">患者评分 {{ doctor.rating }} · 累计接诊 {{ doctor.visitCount }} 人次</text>
      </view>
    </view>

    <view class="body">
      <view class="card"><text class="label">专业擅长</text><text class="specialty">{{ doctor.specialty }}</text></view>
      <StatePanel tone="info" title="医生信息为模拟展示" description="当前页面用于确认医生详情的信息层级，后续再由医院后台和 HIS 排班数据驱动。" />
      <view class="card section">
        <view class="head"><text class="title">最近可预约</text><text class="hint">近7天</text></view>
        <view v-if="doctorSchedules.length" class="schedule" v-for="s in doctorSchedules" :key="s.id">
          <view><text class="date">{{ s.week }} · {{ s.date }}</text><text class="time">{{ s.period }} {{ s.time }} · {{ s.clinic }}</text></view>
          <view class="right"><text class="remain">余 {{ s.remaining }} 号</text><text class="fee">¥{{ s.fee }}</text></view>
        </view>
        <StatePanel v-else tone="neutral" title="近期暂无可预约排班" description="可返回查看同科室其他医生。" />
      </view>
      <view class="card section"><text class="title">医生简介</text><text class="paragraph">长期从事{{ department?.name }}临床诊疗工作，关注常见病、慢性病的规范化诊治与长期管理。该内容为产品模型模拟文案，正式上线后由医院维护医生简介、学术任职与专业特长。</text></view>
      <view class="card section"><text class="title">就诊提示</text><view class="tip"><text class="dot"></text><text>请按预约时段提前 15 分钟到院签到。</text></view><view class="tip"><text class="dot"></text><text>如医生临时停诊，将通过小程序消息及时通知。</text></view></view>
    </view>
    <view class="bottom"><view><text class="small">专家挂号费</text><text class="price">¥{{ doctor.fee }}</text></view><button class="primary" @tap="book">立即预约</button></view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa;padding-bottom:150rpx}.hero{padding:44rpx 30rpx 38rpx;background:#fff;display:flex;align-items:center;gap:24rpx}.avatar{width:132rpx;height:132rpx;border-radius:38rpx;background:linear-gradient(145deg,#e8f2ff,#f5f9ff);color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:48rpx;font-weight:800}.identity{flex:1}.name{font-size:36rpx;font-weight:800;color:#18212f}.level{margin-left:14rpx;font-size:21rpx;color:#66717f}.department{display:block;margin-top:12rpx;font-size:25rpx;color:#3f4a57}.meta{display:block;margin-top:10rpx;font-size:20rpx;color:#9199a4}.body{padding:22rpx 28rpx}.card{padding:28rpx;background:#fff;border-radius:28rpx;box-shadow:0 10rpx 30rpx rgba(31,58,89,.04);margin-bottom:20rpx}.label{font-size:21rpx;color:#7d8794}.specialty{display:block;margin-top:10rpx;font-size:26rpx;font-weight:650;line-height:1.7;color:#1f2937}.section{margin-top:20rpx}.head{display:flex;align-items:center;justify-content:space-between}.title{font-size:28rpx;font-weight:750}.hint{font-size:20rpx;color:#9aa1aa}.schedule{display:flex;align-items:center;justify-content:space-between;padding:22rpx 0;border-bottom:1rpx solid #eef1f4}.schedule:last-child{border-bottom:0}.date{display:block;font-size:24rpx;font-weight:700}.time{display:block;margin-top:7rpx;font-size:20rpx;color:#77818e}.right{text-align:right}.remain{display:block;font-size:20rpx;color:#159447}.fee{display:block;margin-top:6rpx;font-size:25rpx;font-weight:750;color:#1677ff}.paragraph{display:block;margin-top:14rpx;font-size:23rpx;line-height:1.8;color:#5f6976}.tip{display:flex;gap:14rpx;margin-top:16rpx;font-size:22rpx;line-height:1.6;color:#67717e}.dot{width:10rpx;height:10rpx;border-radius:50%;background:#1677ff;margin-top:13rpx;flex:none}.bottom{position:fixed;left:0;right:0;bottom:0;background:#fff;padding:18rpx 28rpx calc(18rpx + env(safe-area-inset-bottom));display:flex;align-items:center;justify-content:space-between;box-shadow:0 -8rpx 28rpx rgba(30,50,80,.06)}.small{display:block;font-size:18rpx;color:#9299a3}.price{display:block;margin-top:2rpx;font-size:36rpx;font-weight:800;color:#ff5a36}.primary{margin:0;width:300rpx;height:80rpx;line-height:80rpx;border-radius:24rpx;background:#1677ff;color:#fff;font-size:26rpx;font-weight:700}
</style>

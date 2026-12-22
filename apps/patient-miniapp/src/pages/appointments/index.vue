<script setup lang="ts">
import { computed, ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { getPatientSession } from '../../api/patient'
import ConfirmSheet from '../../components/ConfirmSheet.vue'
import { cancelAppointment, getAppointments, type AppointmentDto } from '../../api/booking'

const tabs = ['全部','待就诊','已完成','已取消']
const identity = ref(getPatientSession())
const active = ref('全部')
const appointments = ref<AppointmentDto[]>([])
const cancelTarget = ref<string | null>(null)
const loading = ref(false)

const visible = computed(() => appointments.value.filter(a => {
  const status = statusOf(a)
  return active.value === '全部' || status === active.value
}))
function statusOf(a: AppointmentDto) {
  return a.status === 'Confirmed' ? '待就诊' : a.status === 'Cancelled' ? '已取消' : '已完成'
}
async function load() {
  loading.value = true
  try {
    identity.value = getPatientSession()
    if (!identity.value) { appointments.value = []; uni.reLaunch({ url: '/pages/patient-login/index' }); return }
    appointments.value = await getAppointments(identity.value.patientId)
  }
  catch (error) { uni.showToast({ title: error instanceof Error ? error.message : '预约记录加载失败', icon: 'none' }) }
  finally { loading.value = false }
}
async function confirmCancel() {
  if (!cancelTarget.value) return
  try {
    await cancelAppointment(cancelTarget.value, identity.value!.patientId)
    cancelTarget.value = null
    uni.showToast({ title: '预约已取消', icon: 'success' })
    await load()
  } catch (error) {
    uni.showToast({ title: error instanceof Error ? error.message : '取消预约失败', icon: 'none' })
  }
}
onShow(() => { void load() })
</script>

<template>
  <view class="page">
    <view class="tabs"><text v-for="tab in tabs" :key="tab" :class="{active:active===tab}" @tap="active=tab">{{ tab }}</text></view>
    <view class="body">
      <view v-if="loading" class="empty"><text class="empty-title">正在加载预约记录…</text></view>
      <view v-else-if="visible.length">
        <view class="card" v-for="a in visible" :key="a.id">
          <view class="head"><text class="date">{{ a.visitDate }}</text><text :class="['status',statusOf(a)==='已完成'?'done':'',statusOf(a)==='已取消'?'cancelled':'']">{{ statusOf(a) }}</text></view>
          <text class="patient-name">患者：{{ a.patientName }}</text><text class="doctor">{{ a.department }} · {{ a.doctor }}</text>
          <text class="meta">{{ a.visitDate }} {{ a.visitTime }} · {{ a.location }}</text>
          <view class="info">
            <view><text class="label">预约单号</text><text class="value">{{ a.appointmentNo }}</text></view>
            <view><text class="label">挂号费</text><text class="value blue">¥{{ a.fee.toFixed(2) }}</text></view>
          </view>
          <view class="actions" v-if="statusOf(a)==='待就诊'">
            <button class="ghost" @tap="cancelTarget=a.id">取消预约</button>
          </view>
          <view class="actions" v-else-if="statusOf(a)==='已完成'">
            <button class="primary" @tap="uni.navigateTo({url:'/pages/registration/index'})">再次预约</button>
          </view>
        </view>
      </view>
      <view v-else class="empty"><text class="empty-icon">○</text><text class="empty-title">{{ identity ? '暂无'+(active==='全部'?'预约记录':active+'记录') : '请先进行身份证号登录' }}</text><text class="empty-sub">{{ identity ? '切换其他分类查看，或前往预约挂号。' : '输入身份证号码后即可查看预约记录。' }}</text><button @tap="uni.navigateTo({url: identity ? '/pages/registration/index' : '/pages/patient-login/index'})">{{ identity ? '预约挂号' : '身份证号登录' }}</button></view>
    </view>
    <ConfirmSheet :visible="!!cancelTarget" title="确认取消预约？" description="取消后号源将释放给其他患者。请确认是否继续。" confirm-text="确认取消" danger @cancel="cancelTarget=null" @confirm="confirmCancel" />
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.tabs{display:flex;padding:0 24rpx;background:#fff;position:sticky;top:0;z-index:5}.tabs text{flex:1;padding:24rpx 0;text-align:center;color:#7e8793;font-size:22rpx;border-bottom:4rpx solid transparent}.tabs .active{color:#1677ff;font-weight:700;border-bottom-color:#1677ff}.body{padding:22rpx 28rpx}.card{margin-bottom:18rpx;padding:26rpx;background:#fff;border-radius:28rpx;box-shadow:0 8rpx 28rpx rgba(30,60,90,.05)}.head,.info,.actions{display:flex;align-items:center;justify-content:space-between}.date{font-size:22rpx;color:#7e8793}.status{padding:5rpx 12rpx;border-radius:10rpx;background:#eaf8ef;color:#159447;font-size:19rpx}.status.done{background:#f0f2f5;color:#7f8792}.status.cancelled{background:#fff0ed;color:#d94f32}.patient-name{display:block;margin-top:14rpx;color:#6f7a88;font-size:21rpx}.doctor{display:block;margin-top:18rpx;font-size:28rpx;font-weight:750}.meta{display:block;margin-top:8rpx;color:#87909b;font-size:21rpx}.info{margin-top:22rpx;padding:18rpx 0;border-top:1rpx solid #eef0f2;border-bottom:1rpx solid #eef0f2}.info>view{width:50%;text-align:center}.info>view+view{border-left:1rpx solid #eef0f2}.label{display:block;color:#959da7;font-size:18rpx}.value{display:block;margin-top:5rpx;font-size:23rpx;font-weight:800}.blue{color:#1677ff}.actions{justify-content:flex-end;gap:14rpx;margin-top:20rpx}.actions button{margin:0;min-width:190rpx;height:66rpx;line-height:66rpx;border-radius:20rpx;font-size:22rpx}.ghost{background:#fff;border:1rpx solid #dfe3e8;color:#69737f}.primary{background:#1677ff;color:#fff}.empty{padding:90rpx 30rpx;text-align:center}.empty-icon{display:block;font-size:64rpx;color:#c2c8d0}.empty-title{display:block;margin-top:18rpx;font-size:27rpx;font-weight:750}.empty-sub{display:block;margin-top:10rpx;color:#939ba5;font-size:21rpx}.empty button{margin-top:26rpx;width:240rpx;height:72rpx;line-height:72rpx;border-radius:22rpx;background:#1677ff;color:#fff;font-size:23rpx}
</style>

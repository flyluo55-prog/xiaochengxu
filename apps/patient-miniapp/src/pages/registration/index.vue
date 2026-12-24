<script setup lang="ts">
import { computed, ref } from 'vue'
import { onLoad, onShow } from '@dcloudio/uni-app'
import { clearPatientSession, getPatientSession, updatePatientName } from '../../api/patient'
import { createAppointment, getDepartments, getSchedules, type DepartmentDto, type ScheduleDto } from '../../api/booking'

const departments = ref<DepartmentDto[]>([])
const schedules = ref<ScheduleDto[]>([])
const selectedDepartmentId = ref('')
const selectedDate = ref(formatDate(new Date()))
const selectedScheduleId = ref('')
const patientName = ref(getPatientSession()?.patientName ?? '')
const submitting = ref(false)
const submitted = ref(false)

function formatDate(value: Date) {
  return `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, '0')}-${String(value.getDate()).padStart(2, '0')}`
}
const dateOptions = computed(() => Array.from({ length: 7 }, (_, i) => {
  const d = new Date()
  d.setDate(d.getDate() + i)
  const date = formatDate(d)
  const week = i === 0 ? '今天' : i === 1 ? '明天' : ['周日','周一','周二','周三','周四','周五','周六'][d.getDay()]
  return { date, week, label: `${d.getMonth() + 1}/${d.getDate()}`, active: date === selectedDate.value }
}))
const department = computed(() => departments.value.find(x => x.id === selectedDepartmentId.value))
const schedule = computed(() => schedules.value.find(x => x.id === selectedScheduleId.value))

async function loadSchedules() {
  if (!selectedDepartmentId.value) return
  schedules.value = await getSchedules(selectedDepartmentId.value, selectedDate.value)
  selectedScheduleId.value = schedules.value[0]?.id ?? ''
}
async function initialize() {
  try {
    departments.value = await getDepartments()
    const preferred = departments.value.find(x => x.name === '内科') ?? departments.value[0]
    if (preferred) {
      selectedDepartmentId.value = preferred.id
      await loadSchedules()
    }
  } catch (error) {
    uni.showToast({ title: error instanceof Error ? error.message : '加载挂号信息失败', icon: 'none' })
  }
}
async function chooseDepartment(id: string) {
  selectedDepartmentId.value = id
  selectedScheduleId.value = ''
  try { await loadSchedules() }
  catch (error) { uni.showToast({ title: error instanceof Error ? error.message : '排班加载失败', icon: 'none' }) }
}
async function chooseDate(date: string) {
  selectedDate.value = date
  selectedScheduleId.value = ''
  try { await loadSchedules() }
  catch (error) { uni.showToast({ title: error instanceof Error ? error.message : '排班加载失败', icon: 'none' }) }
}
function changePatient() {
  clearPatientSession()
  uni.reLaunch({ url: '/pages/patient-login/index' })
}
async function submit() {
  if (submitting.value) return
  if (!schedule.value) return uni.showToast({ title: '请选择有排班的日期和时段', icon: 'none' })
  if (!patientName.value.trim()) return uni.showToast({ title: '请填写患者姓名', icon: 'none' })
  const identity = getPatientSession()
  if (!identity) { uni.reLaunch({ url: '/pages/patient-login/index' }); return }
  submitting.value = true
  try {
    await createAppointment(identity.patientId, patientName.value.trim(), schedule.value.id)
    updatePatientName(patientName.value.trim())
    submitted.value = true
    uni.showToast({ title: '预约成功', icon: 'success' })
  } catch (error) {
    uni.showToast({ title: error instanceof Error ? error.message : '预约失败，请重试', icon: 'none' })
    await loadSchedules()
  } finally { submitting.value = false }
}
onLoad(() => { void initialize() })
onShow(() => {
  const session = getPatientSession()
  if (!session) { uni.reLaunch({ url: '/pages/patient-login/index' }); return }
  patientName.value = session.patientName ?? ''
})
</script>

<template>
  <view class="page">
    <view class="patient-bar" @tap="changePatient">
      <view><text class="muted">当前患者手机号</text><text class="patient-name">{{ getPatientSession()?.maskedPhoneNumber || '未登录' }}</text></view>
      <text class="link">切换患者 ›</text>
    </view>

    <view v-if="submitted" class="success">
      <view class="success-icon">✓</view>
      <text class="success-title">预约成功</text>
      <text class="success-sub">已为 {{ patientName }} 完成预约</text>
      <view class="result-card">
        <view><text>科室</text><strong>{{ department?.name }}</strong></view>
        <view><text>号别</text><strong>普通号（不指定医生）</strong></view>
        <view><text>时间</text><strong>{{ schedule?.date }} {{ schedule?.period }} {{ schedule?.time }}</strong></view>
      </view>
      <button class="primary full" @tap="submitted=false;selectedScheduleId='';void loadSchedules()">返回预约</button>
    </view>

    <template v-else>
      <view class="intro"><text class="intro-title">预约挂号</text><text class="intro-sub">选择科室、日期和普通号时段</text></view>
      <view class="panel">
        <text class="section-title">选择科室</text>
        <view class="departments">
          <view v-for="d in departments" :key="d.id" class="department" :class="{active:selectedDepartmentId===d.id}" @tap="chooseDepartment(d.id)">
            <text class="dept-icon">{{ d.name.slice(0,1) }}</text><text>{{ d.name }}</text>
          </view>
        </view>
      </view>
      <view class="panel">
        <view class="heading"><text class="section-title">选择就诊日期</text><text class="muted">未来7天</text></view>
        <scroll-view scroll-x class="dates" :show-scrollbar="false">
          <view class="date-row">
            <view v-for="d in dateOptions" :key="d.date" class="date-item" :class="{active:d.active}" @tap="chooseDate(d.date)">
              <text class="date-week">{{ d.week }}</text><text class="date-label">{{ d.label }}</text>
            </view>
          </view>
        </scroll-view>
        <text class="section-title period-heading">选择普通号时段</text>
        <view v-if="schedules.length" class="schedule-list">
          <view v-for="s in schedules" :key="s.id" class="schedule" :class="{selected:selectedScheduleId===s.id}" @tap="selectedScheduleId=s.id">
            <view class="period-icon">普</view>
            <view class="schedule-info"><text class="schedule-title">{{ s.period }}普通号</text><text class="schedule-time">{{ s.time }}</text></view>
            <text class="select-state">{{ selectedScheduleId===s.id ? '已选择' : '选择' }}</text>
          </view>
        </view>
        <view v-else class="empty">该日期暂无开放排班，请选择其他日期。</view>
      </view>
      <view class="panel">
        <text class="section-title">就诊人信息</text>
        <view class="name-field"><text>患者姓名</text><input v-model="patientName" maxlength="30" placeholder="请输入患者真实姓名" /></view>
        <view class="notice">当前仅开放普通号，不指定医生。每个手机号在同一科室同一时段仅允许一条有效预约。</view>
      </view>
      <view class="bottom-actions">
        <button class="primary" :disabled="submitting || !schedule" @tap="submit">{{ submitting ? '提交中…' : '确认预约' }}</button>
      </view>
    </template>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa;padding-bottom:130rpx}.patient-bar{padding:22rpx 28rpx;background:#fff;display:flex;align-items:center;justify-content:space-between}.muted{color:#9099a4;font-size:20rpx}.patient-name{display:block;margin-top:4rpx;font-size:26rpx;font-weight:750}.link{color:#5573ef;font-size:21rpx}.intro{padding:28rpx 30rpx 12rpx}.intro-title{display:block;font-size:36rpx;font-weight:800;color:#202936}.intro-sub{display:block;margin-top:8rpx;color:#8b95a2;font-size:21rpx}.panel{margin:18rpx 24rpx;padding:26rpx;background:#fff;border-radius:24rpx}.section-title{font-size:26rpx;font-weight:800;color:#202936}.departments{display:grid;grid-template-columns:repeat(4,1fr);gap:12rpx;margin-top:22rpx}.department{display:flex;flex-direction:column;align-items:center;gap:10rpx;padding:18rpx 4rpx;border:2rpx solid #edf0f4;border-radius:18rpx;color:#4d5866;font-size:21rpx}.department.active{border-color:#7189f2;background:#f1f4ff;color:#5573ef;font-weight:750}.dept-icon{width:58rpx;height:58rpx;display:flex;align-items:center;justify-content:center;border-radius:18rpx;background:#eef3ff;color:#5573ef;font-size:30rpx;font-weight:800}.heading{display:flex;align-items:center;justify-content:space-between}.dates{margin-top:20rpx;white-space:nowrap}.date-row{display:flex;gap:12rpx}.date-item{width:100rpx;flex:none;display:flex;flex-direction:column;align-items:center;justify-content:center;padding:16rpx 4rpx;border:1rpx solid #edf0f4;border-radius:16rpx}.date-week{font-size:20rpx;color:#7c8794}.date-label{margin-top:8rpx;font-size:25rpx;font-weight:750;color:#263140}.date-item.active{border:2rpx solid #7189f2;background:#eef2ff}.date-item.active text{color:#5573ef}.period-heading{display:block;margin-top:28rpx}.schedule-list{margin-top:14rpx}.schedule{display:flex;align-items:center;gap:16rpx;padding:20rpx 4rpx;border-top:1rpx solid #eef0f3}.schedule.selected{background:#f8f9ff}.period-icon{width:66rpx;height:66rpx;display:flex;align-items:center;justify-content:center;border-radius:20rpx;background:#eaf3ff;color:#5573ef;font-size:25rpx;font-weight:800}.schedule-info{flex:1}.schedule-title{display:block;font-size:24rpx;font-weight:750}.schedule-time{display:block;margin-top:7rpx;color:#8c96a2;font-size:20rpx}.select-state{padding:9rpx 20rpx;border:1rpx solid #5573ef;border-radius:999rpx;color:#5573ef;font-size:19rpx}.schedule.selected .select-state{background:#5573ef;color:#fff}.empty{padding:38rpx 10rpx;text-align:center;color:#9aa1aa;font-size:21rpx}.name-field{margin-top:20rpx;padding:18rpx;background:#f6f8fb;border-radius:16rpx}.name-field>text{display:block;font-size:21rpx;font-weight:700}.name-field input{margin-top:12rpx;height:70rpx;padding:0 14rpx;background:#fff;border-radius:12rpx;font-size:23rpx}.notice{margin-top:18rpx;padding:16rpx;border-radius:14rpx;background:#f7f8fa;color:#7b8490;font-size:19rpx;line-height:1.6}.bottom-actions{position:fixed;left:0;right:0;bottom:0;padding:18rpx 24rpx calc(18rpx + env(safe-area-inset-bottom));background:#fff;box-shadow:0 -8rpx 24rpx rgba(30,50,80,.06)}.bottom-actions button{height:76rpx;line-height:76rpx;border-radius:20rpx;font-size:24rpx}.primary{width:100%;background:#5573ef;color:#fff}.primary[disabled]{background:#cbd2dc}.success{padding:90rpx 32rpx;text-align:center}.success-icon{margin:0 auto;width:100rpx;height:100rpx;border-radius:50%;background:#e8f7ee;color:#159447;display:flex;align-items:center;justify-content:center;font-size:46rpx;font-weight:800}.success-title{display:block;margin-top:24rpx;font-size:36rpx;font-weight:800}.success-sub{display:block;margin-top:8rpx;color:#8d96a1;font-size:21rpx}.result-card{margin:30rpx 0;padding:10rpx 24rpx;background:#fff;border-radius:24rpx;text-align:left}.result-card>view{display:flex;justify-content:space-between;padding:18rpx 0;border-bottom:1rpx solid #eef0f3;font-size:21rpx}.result-card strong{font-size:22rpx}.full{width:100%}
</style>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { onLoad, onShow } from '@dcloudio/uni-app'
import { clearPatientSession, getPatientSession, updatePatientName } from '../../api/patient'
import { createAppointment, getDepartments, getDoctors, getSchedules, type DepartmentDto, type DoctorDto, type ScheduleDto } from '../../api/booking'

const step = ref(1)
const mode = ref<'date'|'doctor'>('date')
const activeCategory = ref('内科')
const selectedDepartment = ref('')
const selectedDoctor = ref('')
const selectedSchedule = ref('')
const departments = ref<DepartmentDto[]>([])
const doctors = ref<DoctorDto[]>([])
const schedules = ref<ScheduleDto[]>([])
const submitted = ref(false)
const submitting = ref(false)
const patientName = ref(getPatientSession()?.patientName ?? '')
const categoryMap: Record<string,string[]> = {
  '多学科门诊': [], '内科': ['d01','d02','d03'], '外科': ['d04'],
  '妇产科': [], '儿科': [], '老年医学科': [],
  '著名专家门诊': ['d01','d02','d03'], '眼科': [], '口腔科': [],
  '皮肤性病科': [], '康复医学科': [], '疼痛医学科': []
}
const categories = Object.keys(categoryMap)
const categoryDepartments = computed(() => {
  const ids = categoryMap[activeCategory.value]
  return !ids?.length ? departments.value.slice(0,2) : departments.value.filter(x => ids.includes(x.id))
})
const visibleDoctors = computed(() => doctors.value.filter(x => x.departmentId === selectedDepartment.value))
const visibleSchedules = computed(() => schedules.value)
const department = computed(() => departments.value.find(x => x.id === selectedDepartment.value))
const doctor = computed(() => doctors.value.find(x => x.id === selectedDoctor.value))
const schedule = computed(() => schedules.value.find(x => x.id === selectedSchedule.value))
function formatDate(date: Date) {
  return `${date.getFullYear()}-${String(date.getMonth()+1).padStart(2,'0')}-${String(date.getDate()).padStart(2,'0')}`
}
const selectedDate = ref(formatDate(new Date()))
const dateOptions = computed(() => Array.from({ length: 7 }, (_, index) => {
  const d = new Date()
  d.setDate(d.getDate() + index)
  const date = formatDate(d)
  return {
    date,
    week: index === 0 ? '今天' : index === 1 ? '明天' : ['周日','周一','周二','周三','周四','周五','周六'][d.getDay()],
    label: `${String(d.getMonth()+1).padStart(2,'0')}/${String(d.getDate()).padStart(2,'0')}`,
    active: date === selectedDate.value
  }
}))

async function initialize(requestedDoctorId?: string) {
  try {
    departments.value = await getDepartments()
    if (requestedDoctorId) {
      const allDoctors = await getDoctors()
      doctors.value = allDoctors
      const requested = allDoctors.find(x => x.id === requestedDoctorId)
      if (requested) {
        selectedDepartment.value = requested.departmentId
        selectedDoctor.value = requested.id
        await loadSchedules(requested.id)
        step.value = 3
        return
      }
    }
    const first = departments.value[0]
    if (first) await chooseDepartment(first.id)
  } catch (error) {
    uni.showToast({ title: error instanceof Error ? error.message : '加载挂号信息失败', icon: 'none' })
  }
}
async function loadSchedules(doctorId: string, date = selectedDate.value) {
  schedules.value = await getSchedules(doctorId, date)
  selectedSchedule.value = schedules.value.find(x => x.remaining > 0)?.id ?? ''
}
async function chooseDate(date: string) {
  selectedDate.value = date
  if (!selectedDoctor.value) return
  try {
    await loadSchedules(selectedDoctor.value, date)
  } catch (error) {
    uni.showToast({ title: error instanceof Error ? error.message : '排班加载失败', icon: 'none' })
  }
}
onLoad((options) => { void initialize(options?.doctorId) })
onShow(() => {
  const session = getPatientSession()
  if (!session) { uni.reLaunch({ url: '/pages/patient-login/index' }); return }
  patientName.value = session.patientName ?? ''
})
function selectCategory(name:string) {
  activeCategory.value=name
  const first = categoryDepartments.value[0]
  if (first) void chooseDepartment(first.id)
}
async function chooseDepartment(id:string) {
  selectedDepartment.value=id
  try {
    doctors.value = await getDoctors(id)
    const first = doctors.value[0]
    selectedDoctor.value = first?.id ?? ''
    if (first) await loadSchedules(first.id)
    else { schedules.value = []; selectedSchedule.value = '' }
  } catch (error) {
    uni.showToast({ title: error instanceof Error ? error.message : '医生信息加载失败', icon: 'none' })
  }
}
async function chooseDoctor(id:string) {
  selectedDoctor.value=id
  try { await loadSchedules(id) }
  catch (error) { uni.showToast({ title: error instanceof Error ? error.message : '排班加载失败', icon: 'none' }) }
}
function next() {
  if (step.value===1 && !selectedDepartment.value) return uni.showToast({title:'请先选择科室',icon:'none'})
  if (step.value===2 && !selectedDoctor.value) return uni.showToast({title:'该科室暂无可预约医生',icon:'none'})
  if (step.value===3 && !selectedSchedule.value) return uni.showToast({title:'请选择有余号的排班',icon:'none'})
  if(step.value<4) step.value++
}
function prev(){ if(step.value>1) step.value-- }
function changePatient(){ clearPatientSession(); uni.reLaunch({ url: '/pages/patient-login/index' }) }
async function submit() {
  if (submitting.value) return
  if (!schedule.value) return uni.showToast({title:'请先选择号源',icon:'none'})
  if (!patientName.value.trim()) return uni.showToast({title:'请填写患者姓名',icon:'none'})
  if (patientName.value.trim().length > 30) return uni.showToast({title:'姓名不能超过 30 个字符',icon:'none'})
  const identity = getPatientSession()
  if (!identity) { uni.reLaunch({ url: '/pages/patient-login/index' }); return }
  submitting.value = true
  try {
    await createAppointment(identity.patientId, patientName.value.trim(), schedule.value.id)
    updatePatientName(patientName.value)
    submitted.value = true
    uni.showToast({title:'预约成功',icon:'success'})
  } catch (error) {
    uni.showToast({title:error instanceof Error ? error.message : '预约失败，请重试',icon:'none'})
    await loadSchedules(selectedDoctor.value)
  } finally { submitting.value = false }
}
</script>

<template>
  <view class="page">
    <view v-if="submitted" class="success">
      <view class="success-icon">✓</view>
      <text class="success-title">预约成功</text>
      <text class="success-sub">已为 {{ patientName }} 完成预约</text>
      <view class="result-card">
        <view><text>科室</text><strong>{{ department?.name }}</strong></view>
        <view><text>医生</text><strong>{{ doctor?.name }} {{ doctor?.title }}</strong></view>
        <view><text>时间</text><strong>{{ schedule?.date }} {{ schedule?.period }}</strong></view>
        <view><text>费用</text><strong>¥{{ schedule?.fee }}</strong></view>
      </view>
      <button class="primary full" @tap="submitted=false;step=1">继续预约</button>
    </view>

    <template v-else>
      <view class="patient-bar" @tap="changePatient"><view><text class="muted">当前患者手机号</text><text class="patient-name">{{ getPatientSession()?.maskedPhoneNumber || '未登录' }}</text></view><text class="link">切换患者 ›</text></view>

      <view class="steps">
        <text :class="{active:step===1}">科室</text><text :class="{active:step===2}">医生</text><text :class="{active:step===3}">号源</text><text :class="{active:step===4}">确认</text>
      </view>

      <view v-if="step===1" class="dept-layout">
        <scroll-view scroll-y class="category-list">
          <view v-for="name in categories" :key="name" class="category" :class="{active:activeCategory===name}" @tap="selectCategory(name)">{{ name }}</view>
        </scroll-view>
        <scroll-view scroll-y class="dept-list">
          <view class="search-tip">搜索医生、科室名</view>
          <view v-for="d in categoryDepartments" :key="d.id" class="dept-item" :class="{selected:selectedDepartment===d.id}" @tap="chooseDepartment(d.id)">
            <view><text class="dept-name">{{ d.name }}</text><text class="dept-summary">{{ d.summary }}</text><text class="dept-location">{{ d.location }}</text></view><text class="arrow">›</text>
          </view>
          <view class="mock-note">当前为产品模型，仅展示部分科室。正式接入后按医院实际科室树展示。</view>
        </scroll-view>
      </view>

      <view v-if="step===2" class="panel">
        <view class="panel-head"><text class="panel-title">{{ department?.name }}</text><text class="muted">选择医生</text></view>
        <view v-for="d in visibleDoctors" :key="d.id" class="doctor" :class="{selected:selectedDoctor===d.id}" @tap="chooseDoctor(d.id)">
          <view class="avatar">{{ d.name.slice(0,1) }}</view>
          <view class="doctor-main"><text class="doctor-name">{{ d.name }} <small>{{ d.title }}</small></text><text class="specialty">擅长：{{ d.specialty }}</text><text class="doctor-meta">可预约号源以排班页面为准</text></view>
          <view class="doctor-right"><text class="remain">选择医生</text></view>
        </view>
      </view>

      <view v-if="step===3" class="panel schedule-panel">
        <view class="switch-tabs"><text :class="{active:mode==='date'}" @tap="mode='date'">按日期</text><text :class="{active:mode==='doctor'}" @tap="mode='doctor'">按医生</text></view>
        <view class="month-row"><text class="label-title">选择就诊日期</text><text class="month-label">{{ selectedDate.slice(0,7).replace('-', '年') }}月</text></view>
        <scroll-view scroll-x class="dates" :show-scrollbar="false"><view class="date-row"><view v-for="d in dateOptions" :key="d.date" class="date-item" :class="{active:d.active}" @tap="chooseDate(d.date)"><text class="date-week">{{ d.week }}</text><strong>{{ d.label }}</strong></view></view></scroll-view>
        <view class="stock-tip">ⓘ 剩余号源数仅供参考，请以实际号源为准。</view>
        <view class="period-title">● 上午 / 下午号源</view>
        <view v-if="visibleSchedules.length">
          <view v-for="s in visibleSchedules" :key="s.id" class="schedule" :class="{selected:selectedSchedule===s.id}" @tap="selectedSchedule=s.id">
            <view class="ticket-icon">号</view>
            <view class="schedule-main"><text class="schedule-title">{{ doctor?.name }} · {{ s.date }} · {{ s.period }}门诊</text><text class="muted">{{ s.period }} {{ s.time }}</text><text class="stock">剩余号源 {{ s.remaining }}</text></view>
            <view class="schedule-right"><text class="price">¥{{ s.fee }}</text><text class="book-btn">选择</text></view>
          </view>
        </view>
        <view v-else class="empty">当前暂无可预约号源</view>
      </view>

      <view v-if="step===4" class="panel">
        <text class="panel-title">确认预约信息</text>
        <view class="patient-name-field"><text>就诊人姓名（首次预约填写）</text><input v-model="patientName" maxlength="30" placeholder="请输入您的真实姓名" /></view>
        <view class="confirm-card">
          <view><text>患者姓名</text><strong>{{ patientName || '待填写' }}</strong></view>
          <view><text>科室</text><strong>{{ department?.name }}</strong></view>
          <view><text>医生</text><strong>{{ doctor?.name }} {{ doctor?.title }}</strong></view>
          <view><text>时间</text><strong>{{ schedule?.date }} {{ schedule?.period }} {{ schedule?.time }}</strong></view>
          <view><text>挂号费</text><strong class="price">¥{{ schedule?.fee }}</strong></view>
        </view>
        <view class="notice">预约成功后请按预约时段提前到院签到；实际号源、停诊和替诊情况以后端系统为准。</view>
      </view>

      <view class="bottom-actions">
        <button v-if="step>1" class="secondary" @tap="prev">上一步</button>
        <button v-if="step<4" class="primary" @tap="next">下一步</button>
        <button v-else class="primary" :class="{disabled:submitting}" @tap="submit">{{ submitting ? "提交中…" : "确认预约" }}</button>
      </view>
    </template>
  </view>
</template>

<style scoped lang="scss">
.patient-name-field{margin-top:24rpx;padding:20rpx;background:#f6f8fb;border-radius:18rpx}.patient-name-field>text{display:block;font-size:21rpx;font-weight:700}.patient-name-field input{margin-top:12rpx;height:72rpx;padding:0 16rpx;background:#fff;border-radius:12rpx;font-size:23rpx}.page{min-height:100vh;background:#f5f7fa;padding-bottom:140rpx}.patient-bar{padding:22rpx 28rpx;background:#fff;display:flex;align-items:center;justify-content:space-between}.muted{color:#9099a4;font-size:20rpx}.patient-name{display:block;margin-top:4rpx;font-size:26rpx;font-weight:750}.link{color:#5573ef;font-size:21rpx}.steps{display:grid;grid-template-columns:repeat(4,1fr);background:#fff;border-top:1rpx solid #f0f2f5;padding:20rpx 24rpx}.steps text{text-align:center;color:#9ca3ad;font-size:21rpx}.steps .active{color:#5573ef;font-weight:800}.state-wrap{padding:18rpx 24rpx 0}.dept-layout{display:grid;grid-template-columns:190rpx 1fr;height:calc(100vh - 270rpx);background:#fff}.category-list{background:#f7f8fa;height:100%}.category{padding:25rpx 12rpx;text-align:center;font-size:22rpx;color:#5d6672;border-left:6rpx solid transparent}.category.active{background:#fff;color:#5573ef;border-left-color:#5573ef;font-weight:750}.dept-list{height:100%;padding:18rpx 18rpx 40rpx;box-sizing:border-box}.search-tip{padding:18rpx 20rpx;border-radius:18rpx;background:#f5f6f8;color:#a3a9b0;font-size:20rpx}.dept-item{margin-top:14rpx;padding:22rpx;border-radius:18rpx;background:#fff;border:1rpx solid #edf0f4;display:flex;align-items:center;justify-content:space-between}.dept-item.selected{background:#f0f4ff;border-color:#cbd7ff}.dept-name{display:block;font-size:25rpx;font-weight:750}.dept-summary{display:block;margin-top:6rpx;color:#77818e;font-size:19rpx;line-height:1.5}.dept-location{display:block;margin-top:6rpx;color:#a0a6af;font-size:18rpx}.arrow{font-size:32rpx;color:#bbc1c8}.mock-note{margin-top:18rpx;padding:18rpx;border-radius:16rpx;background:#fff8eb;color:#a57625;font-size:18rpx;line-height:1.5}.panel{margin:18rpx 24rpx;padding:26rpx;background:#fff;border-radius:24rpx}.panel-head,.month-row{display:flex;align-items:center;justify-content:space-between}.panel-title{font-size:29rpx;font-weight:800;color:#202936}.doctor{margin-top:16rpx;padding:20rpx;border:2rpx solid #eef0f3;border-radius:20rpx;display:flex;align-items:center;gap:14rpx}.doctor.selected{border-color:#7890f4;background:#f6f8ff}.avatar{width:72rpx;height:72rpx;border-radius:22rpx;background:#eef3ff;color:#5573ef;display:flex;align-items:center;justify-content:center;font-size:28rpx;font-weight:800}.doctor-main{flex:1;min-width:0}.doctor-name{font-size:25rpx;font-weight:750}.doctor-name small{font-size:18rpx;color:#747e8a;font-weight:500}.specialty{display:block;margin-top:6rpx;color:#68727f;font-size:19rpx;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.doctor-meta{display:block;margin-top:5rpx;color:#9aa1aa;font-size:17rpx}.doctor-right{text-align:right}.fee,.price{color:#ff625c;font-size:25rpx;font-weight:800}.remain,.stock{display:block;margin-top:5rpx;color:#159447;font-size:17rpx}.switch-tabs{display:flex;justify-content:center;gap:90rpx;padding-bottom:18rpx;border-bottom:1rpx solid #edf0f3}.switch-tabs text{padding:8rpx 12rpx;color:#a5acb5;font-size:25rpx}.switch-tabs .active{color:#202936;border-bottom:6rpx solid #5573ef;font-weight:800}.month-row{padding:24rpx 0 12rpx}.label-title{color:#5573ef;font-weight:750}.dates{white-space:nowrap}.date-row{display:flex;gap:8rpx}.date-item{flex:none;width:92rpx;min-height:94rpx;padding:13rpx 6rpx;text-align:center;border:1rpx solid #edf0f4;border-radius:16rpx;background:#fff;display:flex;flex-direction:column;align-items:center;justify-content:center}.date-item .date-week{display:block;font-size:20rpx;line-height:1.4;color:#7c8794;white-space:nowrap}.date-item strong{display:block;margin-top:7rpx;font-size:24rpx;line-height:1.2;font-weight:750;white-space:nowrap}.date-item.active{background:#eef2ff;border-color:#7189f2;color:#5573ef}.date-item.active .date-week{color:#5573ef}.month-label{font-size:21rpx;color:#8b95a2}.stock-tip{margin:18rpx -26rpx 0;padding:16rpx 26rpx;background:#fff3df;color:#e78a17;font-size:19rpx}.period-title{padding:22rpx 0 10rpx;font-size:23rpx}.schedule{padding:20rpx 0;border-top:1rpx solid #eef0f3;display:flex;align-items:center;gap:14rpx}.schedule.selected{background:#fafbff}.ticket-icon{width:66rpx;height:66rpx;border-radius:50%;background:#e9f4ff;color:#5573ef;display:flex;align-items:center;justify-content:center;font-weight:800}.schedule-main{flex:1}.schedule-title{display:block;font-size:23rpx;font-weight:750}.schedule-right{text-align:right}.book-btn{display:block;margin-top:8rpx;padding:6rpx 16rpx;border:2rpx solid #5573ef;border-radius:999rpx;color:#5573ef;font-size:18rpx}.confirm-card{margin-top:20rpx}.confirm-card>view,.result-card>view{display:flex;align-items:center;justify-content:space-between;padding:18rpx 0;border-bottom:1rpx solid #eef0f3;font-size:21rpx}.confirm-card strong,.result-card strong{font-size:22rpx}.notice{margin-top:20rpx;padding:18rpx;border-radius:16rpx;background:#f7f8fa;color:#7b8490;font-size:19rpx;line-height:1.6}.bottom-actions{position:fixed;left:0;right:0;bottom:0;padding:18rpx 24rpx calc(18rpx + env(safe-area-inset-bottom));background:#fff;display:flex;gap:14rpx;box-shadow:0 -8rpx 24rpx rgba(30,50,80,.06)}.bottom-actions button{margin:0;height:72rpx;line-height:72rpx;border-radius:20rpx;font-size:23rpx}.primary{flex:1;background:#5573ef;color:#fff}.secondary{width:190rpx;background:#fff;color:#5f6874;border:1rpx solid #dfe3e8}.disabled{background:#cbd2dc}.success{padding:100rpx 32rpx;text-align:center}.success-icon{margin:0 auto;width:100rpx;height:100rpx;border-radius:50%;background:#e8f7ee;color:#159447;display:flex;align-items:center;justify-content:center;font-size:46rpx;font-weight:800}.success-title{display:block;margin-top:24rpx;font-size:36rpx;font-weight:800}.success-sub{display:block;margin-top:8rpx;color:#8d96a1;font-size:21rpx}.result-card{margin:30rpx 0;padding:10rpx 24rpx;background:#fff;border-radius:24rpx;text-align:left}.full{width:100%}.empty{padding:50rpx 0;text-align:center;color:#9aa1aa}
</style>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { departments, doctors } from '../../mock/data'
import StatePanel from '../../components/StatePanel.vue'

const keyword = ref('')
const active = ref<'全部'|'科室'|'专家'>('全部')

const departmentResults = computed(() => {
  if (active.value === '专家') return []
  const q = keyword.value.trim().toLowerCase()
  return departments.filter(d => !q || d.name.toLowerCase().includes(q) || d.summary.toLowerCase().includes(q))
})

const doctorResults = computed(() => {
  if (active.value === '科室') return []
  const q = keyword.value.trim().toLowerCase()
  return doctors.filter(d => !q || d.name.toLowerCase().includes(q) || d.title.toLowerCase().includes(q) || d.specialty.toLowerCase().includes(q))
})

const empty = computed(() => departmentResults.value.length === 0 && doctorResults.value.length === 0)

function goDepartment(id:string){ uni.navigateTo({ url:`/pages/department-detail/index?id=${id}` }) }
function goDoctor(id:string){ uni.navigateTo({ url:`/pages/doctor-detail/index?id=${id}` }) }
function clear(){ keyword.value='' }
</script>

<template>
  <view class="page">
    <view class="header">
      <view class="search-box">
        <text class="search-icon">⌕</text>
        <input v-model="keyword" confirm-type="search" placeholder="搜索科室、专家、疾病方向" placeholder-class="placeholder" />
        <text v-if="keyword" class="clear" @tap="clear">×</text>
      </view>
      <view class="tabs">
        <text v-for="t in ['全部','科室','专家']" :key="t" :class="{active:active===t}" @tap="active=t as any">{{ t }}</text>
      </view>
    </view>

    <view class="body">
      <StatePanel v-if="empty" title="没有找到相关结果" description="可尝试医生姓名、科室名称或常见疾病关键词。" />

      <template v-if="departmentResults.length">
        <view class="section-head"><text class="title">科室</text><text class="count">{{ departmentResults.length }} 个结果</text></view>
        <view class="card department" v-for="d in departmentResults" :key="d.id" @tap="goDepartment(d.id)">
          <view class="dept-icon">科</view>
          <view class="main"><text class="name">{{ d.name }}</text><text class="summary">{{ d.summary }}</text><text class="location">{{ d.location }}</text></view>
          <text class="arrow">›</text>
        </view>
      </template>

      <template v-if="doctorResults.length">
        <view class="section-head doctor-head"><text class="title">专家医生</text><text class="count">{{ doctorResults.length }} 位结果</text></view>
        <view class="card doctor" v-for="d in doctorResults" :key="d.id" @tap="goDoctor(d.id)">
          <view class="avatar">{{ d.name.slice(0,1) }}</view>
          <view class="main">
            <view><text class="name">{{ d.name }}</text><text class="level">{{ d.title }}</text></view>
            <text class="summary">{{ d.specialty }}</text>
            <text class="available">近期可约 · 余 {{ d.remaining }} 号 · ¥{{ d.fee }}</text>
          </view>
          <text class="arrow">›</text>
        </view>
      </template>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.header{padding:24rpx 28rpx 0;background:#fff}.search-box{height:76rpx;padding:0 22rpx;border-radius:24rpx;background:#f4f6f8;display:flex;align-items:center;gap:14rpx}.search-icon{font-size:29rpx;color:#77818e}.search-box input{flex:1;font-size:24rpx;color:#18212f}.placeholder{color:#a3a9b1}.clear{width:42rpx;height:42rpx;border-radius:50%;background:#e6e9ed;color:#7e8791;display:flex;align-items:center;justify-content:center;font-size:28rpx}.tabs{display:flex;margin-top:18rpx}.tabs text{padding:20rpx 26rpx 18rpx;color:#818a96;font-size:23rpx;border-bottom:4rpx solid transparent}.tabs .active{color:#1677ff;font-weight:700;border-bottom-color:#1677ff}.body{padding:24rpx 28rpx 80rpx}.section-head{display:flex;align-items:center;justify-content:space-between;margin:12rpx 2rpx 14rpx}.doctor-head{margin-top:34rpx}.title{font-size:28rpx;font-weight:760;color:#18212f}.count{font-size:19rpx;color:#9aa1aa}.card{display:flex;align-items:center;gap:18rpx;margin-bottom:16rpx;padding:24rpx;background:#fff;border-radius:28rpx;box-shadow:0 10rpx 30rpx rgba(31,58,89,.05)}.dept-icon,.avatar{width:82rpx;height:82rpx;border-radius:24rpx;background:#eef5ff;color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:29rpx;font-weight:800}.main{flex:1;min-width:0}.name{font-size:26rpx;font-weight:750;color:#18212f}.level{margin-left:10rpx;font-size:19rpx;color:#717b88}.summary{display:block;margin-top:7rpx;color:#6f7884;font-size:20rpx;line-height:1.45;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.location{display:block;margin-top:7rpx;color:#9299a3;font-size:19rpx}.available{display:block;margin-top:8rpx;color:#159447;font-size:19rpx}.arrow{font-size:36rpx;color:#c2c7ce}
</style>

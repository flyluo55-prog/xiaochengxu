<script setup lang="ts">
import { computed } from 'vue'
import { departments, doctors } from '../../mock/data'

const department = computed(() => departments[0])
const experts = computed(() => doctors.filter(x => x.departmentId === department.value.id))

function goDoctor(){ uni.navigateTo({ url:'/pages/doctor-detail/index' }) }
function book(){ uni.navigateTo({ url:'/pages/registration/index' }) }
</script>

<template>
  <view class="page">
    <view class="hero">
      <text class="eyebrow">临床科室</text>
      <text class="name">{{ department.name }}</text>
      <text class="summary">{{ department.summary }}</text>
      <view class="meta"><text>{{ department.location }}</text><text>门诊服务</text></view>
    </view>

    <view class="body">
      <view class="card">
        <text class="title">科室介绍</text>
        <text class="paragraph">科室主要承担常见病、多发病及专科疾病的门诊诊疗与健康管理。模型阶段用于确认患者需要看到的诊疗范围、位置、专家团队和预约入口，正式文案后续由医院科室统一维护。</text>
      </view>

      <view class="card">
        <text class="title">诊疗范围</text>
        <view class="tags"><text>常见病诊疗</text><text>慢病管理</text><text>专病门诊</text><text>复诊随访</text></view>
      </view>

      <view class="card">
        <view class="head"><text class="title">专家团队</text><text class="more" @tap="book">查看排班 ›</text></view>
        <view class="doctor" v-for="d in experts" :key="d.id" @tap="goDoctor">
          <view class="avatar">{{ d.name.slice(0,1) }}</view>
          <view class="main"><text class="doctor-name">{{ d.name }} <text class="doctor-title">{{ d.title }}</text></text><text class="specialty">{{ d.specialty }}</text><text class="available">近期可约 · 余 {{ d.remaining }} 号</text></view>
          <text class="arrow">›</text>
        </view>
      </view>

      <view class="card">
        <text class="title">就诊位置</text>
        <view class="location-row"><view><text class="location">{{ department.location }}</text><text class="sub">到院后可通过“就诊导航”查看楼层位置</text></view><button class="ghost">导航</button></view>
      </view>
    </view>

    <view class="bottom"><button class="primary" @tap="book">预约本科室</button></view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa;padding-bottom:130rpx}.hero{padding:48rpx 32rpx 42rpx;background:linear-gradient(145deg,#1377f3,#3f95f5);color:#fff}.eyebrow{font-size:21rpx;opacity:.78}.name{display:block;margin-top:12rpx;font-size:42rpx;font-weight:800}.summary{display:block;margin-top:14rpx;font-size:24rpx;line-height:1.6;opacity:.9}.meta{display:flex;gap:14rpx;margin-top:22rpx}.meta text{padding:7rpx 14rpx;border-radius:999rpx;background:rgba(255,255,255,.16);font-size:19rpx}.body{padding:22rpx 28rpx}.card{margin-bottom:20rpx;padding:28rpx;background:#fff;border-radius:28rpx;box-shadow:0 10rpx 30rpx rgba(31,58,89,.04)}.title{font-size:28rpx;font-weight:750;color:#18212f}.paragraph{display:block;margin-top:14rpx;font-size:23rpx;line-height:1.8;color:#5f6976}.tags{display:flex;flex-wrap:wrap;gap:12rpx;margin-top:18rpx}.tags text{padding:10rpx 16rpx;border-radius:14rpx;background:#f1f6fd;color:#3e6590;font-size:21rpx}.head{display:flex;align-items:center;justify-content:space-between}.more{font-size:21rpx;color:#1677ff}.doctor{display:flex;align-items:center;gap:18rpx;padding:22rpx 0;border-bottom:1rpx solid #eef1f4}.doctor:last-child{border-bottom:0}.avatar{width:82rpx;height:82rpx;border-radius:24rpx;background:#eaf2ff;color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:30rpx;font-weight:800}.main{flex:1;min-width:0}.doctor-name{font-size:25rpx;font-weight:750}.doctor-title{font-size:19rpx;color:#717b88;font-weight:500}.specialty{display:block;margin-top:7rpx;font-size:20rpx;color:#6d7784;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}.available{display:block;margin-top:7rpx;font-size:19rpx;color:#159447}.arrow{font-size:36rpx;color:#c1c7cf}.location-row{display:flex;align-items:center;justify-content:space-between;margin-top:16rpx}.location{display:block;font-size:25rpx;font-weight:700}.sub{display:block;margin-top:7rpx;font-size:20rpx;color:#8d96a1}.ghost{margin:0;padding:0 22rpx;height:62rpx;line-height:62rpx;border-radius:18rpx;background:#eef5ff;color:#1677ff;font-size:21rpx}.bottom{position:fixed;left:0;right:0;bottom:0;padding:18rpx 28rpx calc(18rpx + env(safe-area-inset-bottom));background:#fff;box-shadow:0 -8rpx 28rpx rgba(30,50,80,.06)}.primary{margin:0;width:100%;height:80rpx;line-height:80rpx;border-radius:24rpx;background:#1677ff;color:#fff;font-size:26rpx;font-weight:700}
</style>

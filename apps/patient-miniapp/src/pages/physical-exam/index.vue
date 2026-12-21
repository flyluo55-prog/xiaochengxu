<script setup lang="ts">
import { computed, ref } from 'vue'
import { physicalPackages } from '../../mock/data'

const selected = ref<string | null>(null)
const booked = ref(false)
const keyword = ref('')
const activeFilter = ref('全部')
const filters = ['全部','基础筛查','中青年','女性','长辈','入职']

const visiblePackages = computed(() => {
  const key = keyword.value.trim()
  return physicalPackages.filter(p => {
    const hitKeyword = !key || `${p.name}${p.tag}${p.suitableFor}${p.summary}`.includes(key)
    const hitFilter = activeFilter.value === '全部'
      || (activeFilter.value === '基础筛查' && p.tag.includes('基础'))
      || (activeFilter.value === '中青年' && (p.name.includes('中青年') || p.suitableFor.includes('职场')))
      || (activeFilter.value === '女性' && (p.name.includes('女性') || p.tag.includes('女性')))
      || (activeFilter.value === '长辈' && (p.name.includes('老年') || p.tag.includes('长辈')))
      || (activeFilter.value === '入职' && p.name.includes('入职'))
    return hitKeyword && hitFilter
  })
})

function choose(id:string){ selected.value=id; booked.value=false }
function book(){
  if (!selected.value) return
  booked.value=true
  uni.showModal({ title:'预约成功', content:'已为张三预约 2026-09-08 上午体检，请按提示空腹到院。', showCancel:false })
}
</script>

<template>
  <view class="page">
    <view class="hero">
      <text class="eyebrow">健康管理中心</text>
      <text class="title">健康体检</text>
      <text class="sub">在线选套餐 · 在线预约 · 报告查询</text>
    </view>

    <view class="quick">
      <view><text class="q-num">1</text><text class="q-title">我的预约</text><text class="q-sub">明日 08:00</text></view>
      <view><text class="q-num">1</text><text class="q-title">体检报告</text><text class="q-sub">1份可查看</text></view>
      <view><text class="q-num">5</text><text class="q-title">体检套餐</text><text class="q-sub">按人群筛选</text></view>
    </view>

    <view class="body">
      <view class="notice"><text class="notice-title">体检提醒</text><text class="notice-desc">明日体检请保持空腹，携带身份证，建议提前 15 分钟到健康管理中心签到。</text></view>

      <view class="search"><text class="search-icon">⌕</text><input v-model="keyword" placeholder="搜索套餐、人群或项目" /></view>
      <scroll-view scroll-x class="filters" :show-scrollbar="false">
        <view class="filter-row"><text v-for="item in filters" :key="item" :class="{active:activeFilter===item}" @tap="activeFilter=item">{{ item }}</text></view>
      </scroll-view>

      <view class="section-head"><text>精选体检套餐</text><text class="hint">{{ visiblePackages.length }} 个结果</text></view>

      <view v-if="visiblePackages.length">
        <view class="pkg" v-for="p in visiblePackages" :key="p.id" :class="{selected:selected===p.id}" @tap="choose(p.id)">
          <view class="pkg-top"><text class="tag">{{ p.tag }}</text><text class="price">¥{{ p.price }}</text></view>
          <text class="name">{{ p.name }}</text>
          <text class="suitable">适合：{{ p.suitableFor }}</text>
          <text class="summary">{{ p.summary }}</text>
          <view class="included"><text>✓ 专业医生解读</text><text>✓ 电子报告</text><text>✓ 异常提醒</text></view>
          <view v-if="selected===p.id" class="booking">
            <view><text class="label">最近可预约</text><text class="date">09月08日 周二 · 上午</text><text class="place">健康管理中心 2F</text></view>
            <button class="book" :disabled="booked" @tap.stop="book">{{ booked?'已预约':'预约体检' }}</button>
          </view>
        </view>
      </view>
      <view v-else class="empty"><text class="empty-title">没有找到匹配套餐</text><text class="empty-sub">可清空搜索词或切换筛选条件。</text></view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.hero{padding:58rpx 30rpx 76rpx;background:linear-gradient(145deg,#0c9c77,#35b897);color:#fff}.eyebrow{font-size:20rpx;opacity:.78}.title{display:block;margin-top:8rpx;font-size:42rpx;font-weight:800}.sub{display:block;margin-top:10rpx;font-size:23rpx;opacity:.88}.quick{margin:-36rpx 28rpx 0;padding:26rpx 12rpx;background:#fff;border-radius:28rpx;display:grid;grid-template-columns:repeat(3,1fr);box-shadow:0 12rpx 30rpx rgba(25,70,60,.08)}.quick>view{text-align:center}.quick>view+view{border-left:1rpx solid #edf0f3}.q-num{display:block;font-size:30rpx;font-weight:800;color:#139b78}.q-title{display:block;margin-top:4rpx;font-size:23rpx;font-weight:700}.q-sub{display:block;margin-top:5rpx;color:#87909b;font-size:18rpx}.body{padding:28rpx}.notice{padding:22rpx 24rpx;background:#edf9f5;border:1rpx solid #d6f1e8;border-radius:22rpx}.notice-title{display:block;color:#118664;font-size:23rpx;font-weight:750}.notice-desc{display:block;margin-top:7rpx;color:#5d776e;font-size:20rpx;line-height:1.6}.search{margin-top:24rpx;height:78rpx;border-radius:22rpx;background:#fff;display:flex;align-items:center;padding:0 22rpx;gap:12rpx}.search-icon{font-size:28rpx;color:#8d96a1}.search input{flex:1;font-size:23rpx}.filters{margin-top:18rpx;white-space:nowrap}.filter-row{display:flex;gap:12rpx}.filter-row text{flex:none;padding:10rpx 18rpx;background:#fff;border-radius:999rpx;color:#67717d;font-size:21rpx}.filter-row text.active{background:#18a07a;color:#fff}.section-head{display:flex;justify-content:space-between;align-items:center;margin-top:28rpx;font-size:28rpx;font-weight:750}.hint{font-size:19rpx;color:#9aa1aa;font-weight:400}.pkg{margin-top:18rpx;padding:26rpx;background:#fff;border:2rpx solid transparent;border-radius:28rpx;box-shadow:0 8rpx 28rpx rgba(30,60,90,.05)}.pkg.selected{border-color:#25ac87}.pkg-top{display:flex;justify-content:space-between;align-items:center}.tag{padding:5rpx 12rpx;border-radius:10rpx;background:#eaf8f3;color:#159472;font-size:19rpx}.price{font-size:31rpx;color:#ff5a36;font-weight:800}.name{display:block;margin-top:15rpx;font-size:29rpx;font-weight:750}.suitable{display:block;margin-top:8rpx;color:#6f7884;font-size:21rpx}.summary{display:block;margin-top:10rpx;color:#9299a3;font-size:20rpx;line-height:1.6}.included{display:flex;flex-wrap:wrap;gap:10rpx 18rpx;margin-top:15rpx;color:#4f7a6d;font-size:18rpx}.booking{margin-top:22rpx;padding-top:20rpx;border-top:1rpx solid #edf0f3;display:flex;align-items:center;justify-content:space-between}.label{display:block;color:#9098a3;font-size:18rpx}.date{display:block;margin-top:5rpx;font-size:22rpx;font-weight:650}.place{display:block;margin-top:4rpx;color:#8d95a0;font-size:18rpx}.book{margin:0;width:190rpx;height:66rpx;line-height:66rpx;background:#18a07a;color:#fff;border-radius:20rpx;font-size:22rpx}.book[disabled]{opacity:.55}.empty{margin-top:18rpx;padding:50rpx 24rpx;text-align:center;background:#fff;border-radius:28rpx}.empty-title{display:block;font-size:25rpx;font-weight:700}.empty-sub{display:block;margin-top:8rpx;color:#969ea8;font-size:20rpx}
</style>

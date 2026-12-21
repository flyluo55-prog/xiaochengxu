<script setup lang="ts">
import { computed, ref } from 'vue'
import BottomNav from '../../components/BottomNav.vue'
import { messages, notices } from '../../mock/data'

const active = ref('全部')
const tabs = ['全部','就诊','报告','缴费','公告']
const readIds = ref<string[]>(messages.filter(x=>x.read).map(x=>x.id))
const unreadCount = computed(()=> messages.filter(x=>!readIds.value.includes(x.id)).length)

const visibleMessages = computed(()=>{
  if(active.value==='全部') return messages
  if(active.value==='公告') return []
  return messages.filter(x=>{
    if(active.value==='报告') return x.type.includes('报告')
    if(active.value==='缴费') return x.type.includes('缴费') || x.type.includes('支付')
    return !x.type.includes('报告') && !x.type.includes('缴费') && !x.type.includes('支付')
  })
})

function markRead(id:string){ if(!readIds.value.includes(id)) readIds.value.push(id) }
function markAll(){ readIds.value = messages.map(x=>x.id); uni.showToast({title:'已全部标记为已读',icon:'success'}) }
</script>

<template>
  <view class="page">
    <view class="header">
      <view><text class="title">消息中心</text><text class="sub">就诊动态、报告提醒与医院通知</text></view>
      <text class="all-read" @tap="markAll">全部已读</text>
    </view>

    <view class="tabs">
      <text v-for="item in tabs" :key="item" :class="{active:active===item}" @tap="active=item">{{ item }}</text>
    </view>

    <view class="body">
      <view class="summary card">
        <view><text class="num">{{ unreadCount }}</text><text class="label">未读消息</text></view>
        <view><text class="num">{{ messages.length }}</text><text class="label">服务提醒</text></view>
        <view><text class="num">{{ notices.length }}</text><text class="label">医院公告</text></view>
      </view>

      <template v-if="active!=='公告'">
        <text class="section-title">{{ active==='全部'?'服务消息':active+'消息' }}</text>
        <view v-if="visibleMessages.length" class="card list">
          <view class="msg" v-for="item in visibleMessages" :key="item.id" @tap="markRead(item.id)">
            <view class="type">{{ item.type.slice(0,1) }}</view>
            <view class="content">
              <view class="line"><text class="name">{{ item.title }}</text><view v-if="!readIds.includes(item.id)" class="unread"></view></view>
              <text class="desc">{{ item.summary }}</text>
              <text class="time">{{ item.time }}</text>
            </view>
            <text class="arrow">›</text>
          </view>
        </view>
        <view v-else class="empty"><text class="empty-title">暂无相关消息</text><text class="empty-sub">新的就诊动态会及时显示在这里。</text></view>
      </template>

      <template v-if="active==='全部' || active==='公告'">
        <text class="section-title">医院公告</text>
        <view class="card list">
          <view class="notice" v-for="item in notices" :key="item.id">
            <text class="badge">{{ item.level }}</text>
            <view class="content"><text class="name">{{ item.title }}</text><text class="time">{{ item.date }}</text></view>
            <text class="arrow">›</text>
          </view>
        </view>
      </template>
    </view>
    <BottomNav active="messages" />
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.header{padding:72rpx 32rpx 28rpx;background:#fff;display:flex;align-items:flex-end;justify-content:space-between}.title{display:block;font-size:40rpx;font-weight:800}.sub{display:block;margin-top:8rpx;color:#8b94a0;font-size:22rpx}.all-read{padding-bottom:4rpx;color:#1677ff;font-size:21rpx}.tabs{display:flex;padding:0 20rpx;background:#fff;border-top:1rpx solid #f2f3f5;overflow-x:auto}.tabs text{flex:1;min-width:112rpx;padding:22rpx 0;text-align:center;font-size:22rpx;color:#7b8591;border-bottom:4rpx solid transparent}.tabs text.active{color:#1677ff;font-weight:700;border-bottom-color:#1677ff}.body{padding:24rpx 28rpx}.card{background:#fff;border-radius:28rpx;box-shadow:0 10rpx 30rpx rgba(32,60,92,.05)}.summary{display:grid;grid-template-columns:repeat(3,1fr);padding:24rpx 8rpx}.summary>view{text-align:center}.summary>view+view{border-left:1rpx solid #edf0f3}.num{display:block;font-size:34rpx;font-weight:800;color:#1677ff}.label{display:block;margin-top:5rpx;font-size:20rpx;color:#8b94a0}.section-title{display:block;margin:30rpx 4rpx 14rpx;font-size:27rpx;font-weight:750}.list{padding:0 24rpx}.msg,.notice{display:flex;align-items:flex-start;gap:18rpx;padding:24rpx 0;border-bottom:1rpx solid #eef0f3}.msg:last-child,.notice:last-child{border-bottom:0}.type{width:66rpx;height:66rpx;border-radius:20rpx;background:#eef5ff;color:#1677ff;display:flex;align-items:center;justify-content:center;font-weight:750;flex:none}.content{flex:1;min-width:0}.line{display:flex;align-items:center;gap:10rpx}.name{font-size:24rpx;font-weight:680;line-height:1.45}.desc{display:block;margin-top:8rpx;font-size:20rpx;color:#7e8794;line-height:1.55}.time{display:block;margin-top:8rpx;font-size:18rpx;color:#a2a8b0}.unread{width:12rpx;height:12rpx;background:#ff4d4f;border-radius:50%;flex:none}.badge{height:38rpx;line-height:38rpx;padding:0 12rpx;border-radius:10rpx;background:#fff3e8;color:#db6b10;font-size:18rpx;flex:none}.arrow{align-self:center;color:#c2c7ce;font-size:32rpx}.empty{padding:50rpx 20rpx;background:#fff;border-radius:28rpx;text-align:center}.empty-title{display:block;font-size:24rpx;font-weight:700}.empty-sub{display:block;margin-top:8rpx;color:#979fa9;font-size:19rpx}
</style>

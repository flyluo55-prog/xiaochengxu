<script setup lang="ts">
import { computed, ref } from 'vue'
import { reports, labItems } from '../../mock/data'
import { getMockScenario } from '../../mock/scenarios'
import StatePanel from '../../components/StatePanel.vue'

const active = ref('全部')
const selected = ref<string | null>(null)
const tabs = ['全部','检验','检查','体检']
const scenario = getMockScenario()
const reportState = computed(() => scenario.reportState ?? 'normal')
const reviewing = computed(() => reportState.value === 'reviewing')
const critical = computed(() => reportState.value === 'critical')
const visible = computed(()=> active.value==='全部' ? reports : reports.filter(x=>x.type===active.value))
const detail = computed(()=> reports.find(x=>x.id===selected.value))
</script>

<template>
  <view class="page">
    <view class="patient"><text>当前就诊人</text><text class="name">张三 · 本人</text></view>
    <view class="tabs"><text v-for="t in tabs" :key="t" :class="{active:active===t}" @tap="active=t">{{ t }}</text></view>

    <view class="notice-wrap" v-if="reviewing || critical">
      <StatePanel v-if="reviewing" tone="info" title="报告正在审核" description="检查已经完成，报告医生正在审核结果。审核完成后将自动开放查看并发送提醒。" />
      <StatePanel v-if="critical" tone="warning" title="有一份报告需要及时关注" description="请按照医院提示联系医生或及时就诊。小程序仅展示医院审核后的结果，不提供自行诊断结论。" />
    </view>

    <view v-if="!selected" class="list">
      <view class="report" v-for="(r,index) in visible" :key="r.id" @tap="!(reviewing && index===0) && (selected=r.id)">
        <view class="top"><text class="type">{{ r.type }}</text><text class="date">{{ r.date }}</text></view>
        <text class="title">{{ r.title }}</text>
        <text class="dept">{{ r.department }}</text>
        <view class="bottom">
          <text class="status" :class="{ pending:reviewing&&index===0, critical:critical&&index===0 }">{{ reviewing&&index===0 ? '待审核' : critical&&index===0 ? '重点提醒' : r.status }}</text>
          <text v-if="!reviewing && r.abnormalCount" class="abnormal">{{ r.abnormalCount }}项异常</text>
          <text class="arrow">{{ reviewing&&index===0 ? '审核完成后可查看' : '查看 ›' }}</text>
        </view>
      </view>
    </view>

    <view v-else class="detail-wrap">
      <view class="back" @tap="selected=null">‹ 返回报告列表</view>
      <StatePanel v-if="critical" tone="warning" title="结果需要关注" description="请结合临床情况咨询医生。若医院另有紧急就诊提示，请优先按医院通知处理。" />
      <view class="detail-card">
        <text class="detail-title">{{ detail?.title }}</text>
        <text class="detail-meta">{{ detail?.department }} · {{ detail?.date }}</text>
        <view v-if="detail?.type==='检验'" class="lab">
          <view class="lab-row head"><text>项目</text><text>结果</text><text>参考范围</text></view>
          <view class="lab-row" v-for="item in labItems" :key="item.name">
            <view><text class="lab-name">{{ item.name }}</text><text class="unit">{{ item.unit }}</text></view>
            <text :class="{warn:item.flag!=='正常'}">{{ item.result }} {{ item.flag==='正常'?'':'↓' }}</text>
            <text>{{ item.range }}</text>
          </view>
        </view>
        <view v-else class="text-report">
          <text class="block-title">检查所见</text>
          <text class="paragraph">双肺纹理清晰，未见明显活动性病灶。纵隔未见明显肿大淋巴结，心影大小正常。</text>
          <text class="block-title">诊断意见</text>
          <text class="paragraph">本次检查未见明显异常，建议结合临床随访。</text>
          <text class="sign">报告医生：赵医生　审核医生：刘医生</text>
        </view>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.patient{padding:22rpx 28rpx;background:#fff;color:#8d96a1;font-size:20rpx}.patient .name{display:block;margin-top:4rpx;color:#19222e;font-size:26rpx;font-weight:700}.tabs{display:flex;padding:0 28rpx;background:#fff;border-top:1rpx solid #f0f1f3}.tabs text{flex:1;padding:24rpx 0;text-align:center;font-size:23rpx;color:#7d8692;border-bottom:4rpx solid transparent}.tabs .active{color:#1677ff;font-weight:700;border-bottom-color:#1677ff}.notice-wrap{padding:22rpx 28rpx 0}.list,.detail-wrap{padding:22rpx 28rpx}.report{margin-bottom:18rpx;padding:26rpx;background:#fff;border-radius:26rpx;box-shadow:0 8rpx 28rpx rgba(30,60,90,.05)}.top,.bottom{display:flex;align-items:center}.top{justify-content:space-between}.type{padding:5rpx 12rpx;border-radius:10rpx;background:#eef5ff;color:#1677ff;font-size:19rpx}.date{font-size:19rpx;color:#9ba2ab}.title{display:block;margin-top:18rpx;font-size:29rpx;font-weight:750}.dept{display:block;margin-top:8rpx;font-size:21rpx;color:#7c8591}.bottom{margin-top:22rpx;padding-top:18rpx;border-top:1rpx solid #eef0f2;gap:14rpx}.status{color:#169652;font-size:20rpx}.status.pending{color:#1677ff}.status.critical{color:#d96b11}.abnormal{padding:4rpx 10rpx;border-radius:9rpx;background:#fff1ed;color:#e45734;font-size:19rpx}.arrow{margin-left:auto;color:#8d96a2;font-size:21rpx}.back{margin:4rpx 0 18rpx;color:#1677ff;font-size:23rpx}.detail-card{margin-top:18rpx;padding:28rpx;background:#fff;border-radius:28rpx}.detail-title{display:block;font-size:34rpx;font-weight:800}.detail-meta{display:block;margin-top:8rpx;color:#8e96a1;font-size:20rpx}.lab{margin-top:28rpx}.lab-row{display:grid;grid-template-columns:1.5fr .8fr 1fr;gap:10rpx;align-items:center;padding:20rpx 0;border-bottom:1rpx solid #eef0f2;font-size:21rpx}.lab-row.head{color:#8f97a2;font-size:19rpx}.lab-name{display:block;font-weight:650}.unit{display:block;margin-top:4rpx;color:#9da4ad;font-size:17rpx}.warn{color:#e34c31;font-weight:750}.text-report{margin-top:28rpx}.block-title{display:block;margin-top:24rpx;font-size:25rpx;font-weight:750}.paragraph{display:block;margin-top:10rpx;line-height:1.8;color:#515b68;font-size:22rpx}.sign{display:block;margin-top:28rpx;padding-top:22rpx;border-top:1rpx solid #eef0f2;color:#8f97a2;font-size:19rpx}
</style>

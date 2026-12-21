<script setup lang="ts">
import { ref } from 'vue'
import { patients } from '../../mock/data'

const selected=ref('p001')
const showAdd=ref(false)
const form=ref({ name:'', relation:'父亲', idCard:'', phone:'' })
const relations=['父亲','母亲','配偶','子女','其他']

function select(id:string){selected.value=id;uni.showToast({title:'已切换就诊人',icon:'success'})}
function submit(){
  if(!form.value.name || !form.value.idCard || !form.value.phone){
    return uni.showToast({title:'请完整填写信息',icon:'none'})
  }
  uni.showModal({title:'绑定成功',content:`已模拟添加就诊人：${form.value.name}（${form.value.relation}）`,showCancel:false})
  showAdd.value=false
  form.value={name:'',relation:'父亲',idCard:'',phone:''}
}
</script>

<template>
  <view class="page">
    <view class="tip"><text class="tip-title">家庭就诊人</text><text>一个微信账号可绑定本人及家属，就诊信息按当前就诊人隔离展示。</text></view>
    <view class="body">
      <view class="patient" v-for="p in patients" :key="p.id" :class="{active:selected===p.id}" @tap="select(p.id)">
        <view class="avatar">{{ p.name.slice(0,1) }}</view>
        <view class="main"><view><text class="name">{{ p.name }}</text><text class="relation">{{ p.relation }}</text><text v-if="p.id==='p001'" class="verified">已实名</text></view><text class="idcard">{{ p.maskedIdCard }}</text><text class="card">门诊号 {{ p.cardNo }}</text></view>
        <view class="right"><view class="check">{{ selected===p.id?'✓':'' }}</view><text class="manage">管理</text></view>
      </view>

      <button class="add" @tap="showAdd=true">+ 添加就诊人</button>
      <view class="security"><text class="security-title">信息安全提示</text><text>身份证号、手机号等敏感信息正式上线后将加密存储并脱敏展示，家属信息需通过身份核验后绑定。</text></view>
    </view>

    <view v-if="showAdd" class="mask" @tap.self="showAdd=false">
      <view class="sheet">
        <view class="sheet-head"><text class="sheet-title">添加就诊人</text><text class="close" @tap="showAdd=false">×</text></view>
        <view class="field"><text>姓名</text><input v-model="form.name" placeholder="请输入真实姓名" /></view>
        <view class="field"><text>与本人关系</text><view class="relations"><text v-for="r in relations" :key="r" :class="{active:form.relation===r}" @tap="form.relation=r">{{ r }}</text></view></view>
        <view class="field"><text>身份证号</text><input v-model="form.idCard" placeholder="请输入身份证号" /></view>
        <view class="field"><text>手机号</text><input v-model="form.phone" type="number" placeholder="请输入手机号" /></view>
        <view class="agreement">提交即表示已获得就诊人授权，并同意医院按隐私政策核验身份信息。</view>
        <button class="submit" @tap="submit">确认添加</button>
      </view>
    </view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa}.tip{padding:22rpx 28rpx;background:#eef5ff;color:#52677f;font-size:20rpx;line-height:1.55}.tip-title{display:block;margin-bottom:4rpx;color:#345b88;font-size:23rpx;font-weight:750}.body{padding:24rpx 28rpx}.patient{display:flex;align-items:center;gap:18rpx;margin-bottom:18rpx;padding:26rpx;background:#fff;border:2rpx solid transparent;border-radius:28rpx}.patient.active{border-color:#1677ff;background:#f8fbff}.avatar{width:82rpx;height:82rpx;border-radius:25rpx;background:#eaf2ff;color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:30rpx;font-weight:800}.main{flex:1}.name{font-size:28rpx;font-weight:750}.relation,.verified{margin-left:10rpx;padding:4rpx 10rpx;border-radius:10rpx;background:#f0f2f5;color:#727b87;font-size:17rpx}.verified{background:#eaf8ef;color:#159447}.idcard,.card{display:block;margin-top:7rpx;color:#87909c;font-size:20rpx}.right{display:flex;flex-direction:column;align-items:center;gap:10rpx}.check{width:40rpx;height:40rpx;border:2rpx solid #d7dbe0;border-radius:50%;display:flex;align-items:center;justify-content:center;color:#1677ff;font-weight:800}.active .check{border-color:#1677ff;background:#eef5ff}.manage{font-size:18rpx;color:#8e96a0}.add{margin-top:12rpx;height:78rpx;line-height:78rpx;border-radius:24rpx;background:#fff;color:#1677ff;font-size:25rpx;font-weight:650}.security{margin-top:22rpx;padding:22rpx;background:#fff;border-radius:22rpx;color:#7d8794;font-size:19rpx;line-height:1.6}.security-title{display:block;margin-bottom:6rpx;color:#4d5967;font-size:21rpx;font-weight:700}.mask{position:fixed;inset:0;background:rgba(10,20,35,.35);display:flex;align-items:flex-end;z-index:50}.sheet{width:100%;padding:28rpx 28rpx calc(30rpx + env(safe-area-inset-bottom));background:#fff;border-radius:34rpx 34rpx 0 0}.sheet-head{display:flex;justify-content:space-between;align-items:center}.sheet-title{font-size:31rpx;font-weight:800}.close{font-size:42rpx;color:#9aa1aa}.field{margin-top:24rpx}.field>text{display:block;margin-bottom:10rpx;font-size:22rpx;font-weight:650}.field input{height:76rpx;padding:0 20rpx;background:#f6f7f9;border-radius:20rpx;font-size:22rpx}.relations{display:flex;gap:10rpx;flex-wrap:wrap}.relations text{padding:9rpx 18rpx;border-radius:999rpx;background:#f3f5f7;color:#68727e;font-size:20rpx}.relations text.active{background:#1677ff;color:#fff}.agreement{margin-top:22rpx;color:#929aa5;font-size:18rpx;line-height:1.55}.submit{margin-top:24rpx;height:80rpx;line-height:80rpx;border-radius:24rpx;background:#1677ff;color:#fff;font-size:25rpx;font-weight:700}
</style>

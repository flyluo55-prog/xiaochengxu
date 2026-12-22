<script setup lang="ts">
import { ref } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { getPatientIdentity, savePatientName } from '../../api/patient'

const name = ref('')
onShow(() => { name.value = getPatientIdentity().name })

function save() {
  const value = name.value.trim()
  if (!value) return uni.showToast({ title: '请输入姓名', icon: 'none' })
  if (value.length > 30) return uni.showToast({ title: '姓名不能超过 30 个字符', icon: 'none' })
  savePatientName(value)
  uni.showToast({ title: '已保存', icon: 'success' })
  setTimeout(() => uni.navigateBack(), 400)
}
</script>

<template>
  <view class="page">
    <view class="intro">
      <view class="avatar">{{ name.trim().slice(0,1) || '患' }}</view>
      <text class="title">患者基本信息</text>
      <text class="sub">无需注册或登录，填写姓名即可预约并查看本设备创建的预约记录。</text>
    </view>
    <view class="form-card">
      <text class="label">患者姓名</text>
      <input v-model="name" class="name-input" maxlength="30" placeholder="请输入真实姓名" />
      <text class="hint">姓名将显示在预约确认信息中。匿名患者标识由系统自动生成并保存在当前设备。</text>
      <button class="save" @tap="save">保存信息</button>
    </view>
    <view class="notice">说明：当前版本没有账号登录和身份核验。更换设备、清除小程序缓存后，原设备的预约记录可能无法自动找回。正式上线前应增加实名核验和安全的记录查询机制。</view>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;background:#f5f7fa;padding:36rpx 28rpx}.intro{display:flex;align-items:center;flex-direction:column;padding:48rpx 20rpx 34rpx}.avatar{width:112rpx;height:112rpx;border-radius:36rpx;background:#e8f1ff;color:#1677ff;display:flex;align-items:center;justify-content:center;font-size:44rpx;font-weight:800}.title{margin-top:22rpx;font-size:32rpx;font-weight:800;color:#202936}.sub{margin-top:12rpx;color:#8993a1;font-size:21rpx;line-height:1.6;text-align:center}.form-card{padding:30rpx;background:#fff;border-radius:26rpx}.label{display:block;font-size:23rpx;font-weight:700}.name-input{height:88rpx;margin-top:16rpx;padding:0 22rpx;background:#f5f7fa;border-radius:16rpx;font-size:26rpx}.hint{display:block;margin-top:14rpx;color:#929ba7;font-size:19rpx;line-height:1.6}.save{margin-top:30rpx;height:84rpx;line-height:84rpx;border-radius:22rpx;background:#1677ff;color:#fff;font-size:26rpx;font-weight:700}.notice{margin-top:22rpx;padding:22rpx;background:#fff8e8;border-radius:18rpx;color:#98702b;font-size:19rpx;line-height:1.65}
</style>

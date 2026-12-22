<script setup lang="ts">
import { ref } from 'vue'
import { loginByIdentityNo } from '../../api/patient-auth'
import { setPatientSession } from '../../api/patient'

const identityNo = ref('')
const submitting = ref(false)

async function login() {
  const value = identityNo.value.trim().toUpperCase()
  if (!/^\\d{17}[\\dX]$/.test(value)) {
    uni.showToast({ title: '请输入正确的18位身份证号码', icon: 'none' })
    return
  }
  submitting.value = true
  try {
    const session = await loginByIdentityNo(value)
    setPatientSession(session)
    uni.showToast({ title: session.isFirstRegistration ? '患者档案已创建' : '识别成功', icon: 'success' })
    setTimeout(() => uni.reLaunch({ url: '/pages/home/index' }), 350)
  } catch (error) {
    uni.showToast({ title: error instanceof Error ? error.message : '识别失败，请重试', icon: 'none' })
  } finally {
    submitting.value = false
  }
}
</script>

<template>
  <view class="page">
    <view class="brand"><view class="mark">H</view><text class="hospital">医院预约挂号</text><text class="subtitle">患者服务平台</text></view>
    <view class="login-card">
      <text class="title">身份证号识别</text>
      <text class="desc">首次输入将自动创建患者档案，再次输入即可识别已有档案。</text>
      <text class="label">居民身份证号码</text>
      <input v-model="identityNo" class="identity-input" maxlength="18" placeholder="请输入18位身份证号码" :adjust-position="true" />
      <button class="submit" :loading="submitting" :disabled="submitting" @tap="login">进入患者服务</button>
      <text class="hint">当前为开发演示模式，仅校验身份证号码格式，不验证持证人身份。请勿输入真实患者身份证号码。</text>
    </view>
    <text class="footer">安全提示：请勿在公共设备上保存或展示个人身份信息。</text>
  </view>
</template>

<style scoped lang="scss">
.page{min-height:100vh;box-sizing:border-box;background:linear-gradient(180deg,#eaf3ff 0,#f5f7fa 52%);padding:110rpx 34rpx 50rpx;display:flex;flex-direction:column}.brand{display:flex;align-items:center;flex-direction:column}.mark{width:92rpx;height:92rpx;border-radius:28rpx;background:#1677ff;color:#fff;display:flex;align-items:center;justify-content:center;font-size:46rpx;font-weight:800;box-shadow:0 12rpx 28rpx rgba(22,119,255,.2)}.hospital{margin-top:24rpx;font-size:34rpx;font-weight:800;color:#202b3a}.subtitle{margin-top:8rpx;color:#8793a3;font-size:21rpx}.login-card{margin-top:66rpx;padding:36rpx 30rpx;background:#fff;border-radius:28rpx;box-shadow:0 14rpx 42rpx rgba(34,65,100,.07)}.title{display:block;font-size:30rpx;font-weight:800;color:#202b3a}.desc{display:block;margin-top:12rpx;color:#8793a3;font-size:21rpx;line-height:1.6}.label{display:block;margin-top:38rpx;font-size:22rpx;font-weight:700;color:#344054}.identity-input{height:88rpx;margin-top:14rpx;padding:0 20rpx;border:1rpx solid #dce4ef;border-radius:14rpx;font-size:25rpx;letter-spacing:1rpx}.submit{margin-top:30rpx;height:86rpx;line-height:86rpx;border-radius:16rpx;background:#1677ff;color:#fff;font-size:26rpx;font-weight:700}.submit[disabled]{opacity:.6}.hint{display:block;margin-top:20rpx;color:#b07831;font-size:18rpx;line-height:1.65}.footer{margin-top:auto;padding-top:50rpx;text-align:center;color:#9aa4b2;font-size:18rpx}
</style>

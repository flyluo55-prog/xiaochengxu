import { request } from './request'
import type { PatientSession } from './patient'

export function loginByPhoneNumber(phoneNumber: string): Promise<PatientSession> {
  return request<PatientSession>('/api/v1/patient/auth/login', 'POST', { phoneNumber })
}

export function sendSmsCode(phoneNumber: string): Promise<never> {
  return request<never>('/api/v1/patient/auth/sms/send', 'POST', { phoneNumber })
}

export function verifySmsCode(phoneNumber: string, code: string): Promise<never> {
  return request<never>('/api/v1/patient/auth/sms/verify', 'POST', { phoneNumber, code })
}

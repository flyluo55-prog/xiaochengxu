import { request } from './request'
import type { PatientSession } from './patient'

export function loginByIdentityNo(identityNo: string): Promise<PatientSession> {
  return request<PatientSession>('/api/v1/patient/auth/login', 'POST', { identityNo })
}

const STORAGE_KEY = 'hospital.patient.identity'

export interface PatientIdentity {
  id: string
  name: string
}

function createLocalPatientId(): string {
  return 'local_' + Date.now().toString(36) + '_' + Math.random().toString(36).slice(2, 14)
}

/** No login: keep a stable anonymous patient key and display name on this device only. */
export function getPatientIdentity(): PatientIdentity {
  const stored = uni.getStorageSync(STORAGE_KEY) as Partial<PatientIdentity> | undefined
  if (stored?.id && typeof stored.id === 'string') {
    return { id: stored.id, name: typeof stored.name === 'string' ? stored.name : '' }
  }
  const identity = { id: createLocalPatientId(), name: '' }
  uni.setStorageSync(STORAGE_KEY, identity)
  return identity
}

export function savePatientName(name: string): PatientIdentity {
  const current = getPatientIdentity()
  const updated = { ...current, name: name.trim() }
  uni.setStorageSync(STORAGE_KEY, updated)
  return updated
}

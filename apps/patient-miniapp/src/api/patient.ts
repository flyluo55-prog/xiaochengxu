export interface PatientSession {
  patientId: string
  maskedIdentityNo: string
  patientName: string | null
  gender: number
  birthDate: string
  isFirstRegistration: boolean
}

// Deliberately memory-only: closing/restarting the mini-program requires entering the ID again.
let currentSession: PatientSession | null = null

export function getPatientSession(): PatientSession | null {
  return currentSession
}

export function setPatientSession(session: PatientSession): void {
  currentSession = session
}

export function updatePatientName(name: string): void {
  if (currentSession) currentSession.patientName = name.trim()
}

export function clearPatientSession(): void {
  currentSession = null
}

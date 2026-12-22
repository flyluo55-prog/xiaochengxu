export interface PatientSession {
  patientId: string
  maskedPhoneNumber: string
  patientName: string | null
  isFirstRegistration: boolean
}

// Memory-only session: re-enter the phone number after the mini-program is closed/backgrounded.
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

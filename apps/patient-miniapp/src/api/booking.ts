import { request } from './request'

export interface DepartmentDto { id: string; name: string; location?: string; summary?: string }
export interface ScheduleDto {
  id: string
  departmentId: string
  departmentName: string
  date: string
  period: string
  time: string
  fee: number
  remaining: number
  status: string
}
export interface AppointmentDto {
  id: string; appointmentNo: string; patientId: string; patientName: string
  department: string; doctor: string; visitDate: string; visitTime: string
  location: string; fee: number; status: string; createdAtUtc: string
}
export const getDepartments = () => request<DepartmentDto[]>('/api/v1/booking/departments')
export const getSchedules = (departmentId: string, date?: string) =>
  request<ScheduleDto[]>(`/api/v1/booking/schedules?departmentId=${encodeURIComponent(departmentId)}${date ? `&date=${encodeURIComponent(date)}` : ''}`)
export const createAppointment = (patientId: string, patientName: string, scheduleId: string) =>
  request<AppointmentDto>('/api/v1/booking/appointments', 'POST', { patientId, patientName, scheduleId })
export const getAppointments = (patientId: string) =>
  request<AppointmentDto[]>(`/api/v1/booking/appointments?patientId=${encodeURIComponent(patientId)}`)
export const cancelAppointment = (id: string, patientId: string) =>
  request<unknown>(`/api/v1/booking/appointments/${encodeURIComponent(id)}?patientId=${encodeURIComponent(patientId)}`, 'DELETE')

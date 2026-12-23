
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? ''

type ApiEnvelope<T> = {
  success: boolean
  data?: T
  code?: string
  message?: string
}

type RequestData = string | Record<string, any> | ArrayBuffer

export function request<T>(
  path: string,
  method: 'GET' | 'POST' | 'DELETE' = 'GET',
  data?: RequestData
): Promise<T> {
  return new Promise((resolve, reject) => {
    uni.request({
      url: `${API_BASE_URL}${path}`,
      method,
      data,
      header: {
        'Content-Type': 'application/json'
      },
      success: (response) => {
        const body = response.data as ApiEnvelope<T>

        if (
          response.statusCode >= 200 &&
          response.statusCode < 300 &&
          body?.success
        ) {
          resolve(body.data as T)
          return
        }

        reject(
          new Error(body?.message || `请求失败（${response.statusCode}）`)
        )
      },
      fail: reject
    })
  })
}

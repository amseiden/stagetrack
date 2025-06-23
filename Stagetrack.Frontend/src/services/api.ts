import axios, { AxiosInstance, AxiosResponse } from 'axios'
import { ApiResponse, Project, Task, User } from '../types'

// API base URLs for different modules
const API_BASE_URLS = {
  users: 'http://localhost:5178',
  tasks: 'http://localhost:5179',
  projects: 'http://localhost:5180',
  inventory: 'http://localhost:5181',
  orders: 'http://localhost:5182',
  reporting: 'http://localhost:5183'
}

// Create axios instances for each module
const createApiInstance = (baseURL: string): AxiosInstance => {
  const instance = axios.create({
    baseURL,
    headers: {
      'Content-Type': 'application/json',
    },
  })

  // Request interceptor to add auth token
  instance.interceptors.request.use(
    (config) => {
      const token = localStorage.getItem('authToken')
      if (token) {
        config.headers.Authorization = `Bearer ${token}`
      }
      return config
    },
    (error) => {
      return Promise.reject(error)
    }
  )

  // Response interceptor to handle errors
  instance.interceptors.response.use(
    (response: AxiosResponse) => {
      return response
    },
    (error) => {
      if (error.response?.status === 401) {
        // Token expired or invalid
        localStorage.removeItem('authToken')
        localStorage.removeItem('user')
        window.location.href = '/login'
      }
      return Promise.reject(error)
    }
  )

  return instance
}

// Create API instances
export const usersApi = createApiInstance(API_BASE_URLS.users)
export const tasksApi = createApiInstance(API_BASE_URLS.tasks)
export const projectsApi = createApiInstance(API_BASE_URLS.projects)
export const inventoryApi = createApiInstance(API_BASE_URLS.inventory)
export const ordersApi = createApiInstance(API_BASE_URLS.orders)
export const reportingApi = createApiInstance(API_BASE_URLS.reporting)

// Generic API helper functions
export const apiGet = async <T>(api: AxiosInstance, endpoint: string): Promise<T> => {
  const response = await api.get<ApiResponse<T>>(endpoint)
  return response.data.data!
}

export const apiPost = async <T>(api: AxiosInstance, endpoint: string, data: any): Promise<T> => {
  const response = await api.post<ApiResponse<T>>(endpoint, data)
  return response.data.data!
}

export const apiPut = async <T>(api: AxiosInstance, endpoint: string, data: any): Promise<T> => {
  const response = await api.put<ApiResponse<T>>(endpoint, data)
  return response.data.data!
}

export const apiDelete = async (api: AxiosInstance, endpoint: string): Promise<void> => {
  await api.delete(endpoint)
}

export const getProjects = async (): Promise<Project[]> => {
  return await apiGet<Project[]>(projectsApi, '/api/project')
}

export interface CreateProjectDto {
  name: string
  description: string
  ecosystemId: string
  systemId: string
}

export const createProject = async (data: CreateProjectDto): Promise<Project> => {
  return await apiPost<Project>(projectsApi, '/api/project', data)
}

export const getTasks = async (): Promise<Task[]> => {
  return await apiGet<Task[]>(tasksApi, '/api/task')
}

export const getUsers = async (): Promise<User[]> => {
  return await apiGet<User[]>(usersApi, '/api/user')
}

export default {
  users: usersApi,
  tasks: tasksApi,
  projects: projectsApi,
  inventory: inventoryApi,
  orders: ordersApi,
  reporting: reportingApi
} 
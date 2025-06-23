// User types
export interface User {
  id: string
  username: string
  email: string
  role: UserRole
  company?: string
  createdAt: string
  updatedAt: string
}

export enum UserRole {
  Admin = 'Admin',
  Company = 'Company',
  Employee = 'Employee',
  Vendor = 'Vendor',
  Customer = 'Customer'
}

// Auth types
export interface LoginCredentials {
  email: string
  password: string
}

export interface AuthResponse {
  token: string
  user: User
}

// Project types
export interface Project {
  id: string
  name: string
  description: string
  ecosystemId: string
  systemId: string
  status: string
  createdAt: string
}

export enum ProjectStatus {
  Planning = 'Planning',
  InProgress = 'InProgress',
  Completed = 'Completed',
  OnHold = 'OnHold',
  Cancelled = 'Cancelled'
}

// Task types
export interface Task {
  id: string
  title: string
  description?: string
  status: TaskStatus
  priority: TaskPriority
  assignedTo?: string
  projectId?: string
  dueDate?: string
  createdAt: string
  updatedAt: string
}

export enum TaskStatus {
  Pending = 'Pending',
  InProgress = 'InProgress',
  Done = 'Done'
}

export enum TaskPriority {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Critical = 'Critical'
}

// Inventory types
export interface InventoryItem {
  id: string
  sku: string
  name: string
  description?: string
  quantity: number
  unit: string
  dimensions?: {
    length: number
    width: number
    height: number
  }
  weight?: number
  temperatureConstraints?: {
    min: number
    max: number
  }
  barcode?: string
  batchNumber?: string
  serialNumber?: string
  rfidTag?: string
  handlingInstructions?: string
  palletizationData?: {
    itemsPerPallet: number
    palletDimensions: {
      length: number
      width: number
      height: number
    }
  }
  company: string
  createdAt: string
  updatedAt: string
}

// Order types
export interface Order {
  id: string
  orderNumber: string
  orderType: OrderType
  status: OrderStatus
  customer?: string
  supplier?: string
  orderDate: string
  expectedDeliveryDate?: string
  actualDeliveryDate?: string
  lineItems: OrderLineItem[]
  createdAt: string
  updatedAt: string
}

export interface OrderLineItem {
  id: string
  inventoryItemId: string
  inventoryItem: InventoryItem
  quantity: number
  unitPrice: number
  totalPrice: number
}

export enum OrderType {
  Inbound = 'Inbound',
  Outbound = 'Outbound'
}

export enum OrderStatus {
  Pending = 'Pending',
  Confirmed = 'Confirmed',
  InTransit = 'InTransit',
  Delivered = 'Delivered',
  Cancelled = 'Cancelled'
}

// API Response types
export interface ApiResponse<T> {
  success: boolean
  data?: T
  message?: string
  errors?: string[]
}

export interface PaginatedResponse<T> {
  items: T[]
  totalCount: number
  pageNumber: number
  pageSize: number
  totalPages: number
} 
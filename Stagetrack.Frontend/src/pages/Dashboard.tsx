import React from 'react'
import { Link } from 'react-router-dom'
import { 
  FolderOpen, 
  CheckSquare, 
  Package, 
  ShoppingCart, 
  TrendingUp,
  Clock,
  AlertTriangle,
  Users
} from 'lucide-react'

const Dashboard: React.FC = () => {
  // Mock data for demo purposes
  const stats = [
    {
      name: 'Active Projects',
      value: '12',
      change: '+2',
      changeType: 'positive',
      icon: FolderOpen,
      href: '/projects'
    },
    {
      name: 'Pending Tasks',
      value: '28',
      change: '+5',
      changeType: 'negative',
      icon: CheckSquare,
      href: '/tasks'
    },
    {
      name: 'Inventory Items',
      value: '1,247',
      change: '+12',
      changeType: 'positive',
      icon: Package,
      href: '/inventory'
    },
    {
      name: 'Open Orders',
      value: '8',
      change: '-3',
      changeType: 'positive',
      icon: ShoppingCart,
      href: '/orders'
    }
  ]

  const recentActivities = [
    {
      id: 1,
      type: 'task',
      message: 'Task "Inventory Count" completed',
      time: '2 hours ago',
      user: 'John Doe'
    },
    {
      id: 2,
      type: 'order',
      message: 'New inbound order #ORD-2024-001 received',
      time: '4 hours ago',
      user: 'System'
    },
    {
      id: 3,
      type: 'project',
      message: 'Project "Q4 Warehouse Optimization" started',
      time: '1 day ago',
      user: 'Jane Smith'
    },
    {
      id: 4,
      type: 'inventory',
      message: 'Low stock alert for SKU ABC-123',
      time: '1 day ago',
      user: 'System'
    }
  ]

  const getActivityIcon = (type: string) => {
    switch (type) {
      case 'task':
        return <CheckSquare className="h-4 w-4 text-green-500" />
      case 'order':
        return <ShoppingCart className="h-4 w-4 text-blue-500" />
      case 'project':
        return <FolderOpen className="h-4 w-4 text-purple-500" />
      case 'inventory':
        return <Package className="h-4 w-4 text-orange-500" />
      default:
        return <Clock className="h-4 w-4 text-gray-500" />
    }
  }

  return (
    <section className="flex flex-col gap-8 w-full">
      {/* Header */}
      <header className="flex flex-col gap-1 pt-2 pb-4 border-b border-japanese-brown dark:border-japanese-brown">
        <h1 className="text-3xl font-bold text-japanese-charcoal dark:text-japanese-beige">Dashboard</h1>
        <p className="text-base text-japanese-brown dark:text-japanese-beige/80">Welcome back! Here's what's happening with your warehouse operations.</p>
      </header>

      {/* Stats Grid */}
      <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
        {stats.map((stat) => {
          const Icon = stat.icon
          return (
            <div key={stat.name} className="kpi-card">
              <Icon className="h-10 w-10 text-japanese-khaki dark:text-japanese-beige" />
              <div className="flex-1">
                <p className="text-sm font-medium text-japanese-brown dark:text-japanese-beige/80">{stat.name}</p>
                <div className="flex items-baseline gap-2">
                  <span className="kpi-number">{stat.value}</span>
                  <span className="kpi-status">{stat.change}</span>
                </div>
              </div>
            </div>
          )
        })}
      </div>

      {/* Content Grid */}
      <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
        {/* Recent Activity */}
        <div className="card flex flex-col gap-4">
          <div className="flex items-center justify-between mb-2">
            <h3 className="dashboard-section-title">Recent Activity</h3>
            <Link to="/reports" className="btn-secondary py-1 px-3 text-xs font-semibold">View all</Link>
          </div>
          <div className="flex flex-col gap-3">
            {recentActivities.map((activity) => (
              <div key={activity.id} className="flex items-start gap-3">
                <div className="flex-shrink-0 mt-0.5">
                  {getActivityIcon(activity.type)}
                </div>
                <div className="flex-1 min-w-0">
                  <p className="text-sm text-japanese-charcoal dark:text-japanese-beige">{activity.message}</p>
                  <div className="flex items-center gap-2 mt-1">
                    <span className="text-xs text-japanese-brown dark:text-japanese-beige/80">{activity.time}</span>
                    <span className="text-xs text-japanese-brown dark:text-japanese-beige/80">•</span>
                    <span className="text-xs text-japanese-brown dark:text-japanese-beige/80">{activity.user}</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>

        {/* Quick Actions */}
        <div className="card flex flex-col gap-3">
          <h3 className="dashboard-section-title">Quick Actions</h3>
          <Link to="/projects/new" className="btn-primary flex items-center gap-2 justify-center">
            <FolderOpen className="h-5 w-5" /> Create New Project
          </Link>
          <Link to="/tasks/new" className="btn-primary flex items-center gap-2 justify-center">
            <CheckSquare className="h-5 w-5" /> Create New Task
          </Link>
          <Link to="/inventory/new" className="btn-primary flex items-center gap-2 justify-center">
            <Package className="h-5 w-5" /> Add Inventory Item
          </Link>
          <Link to="/orders/new" className="btn-primary flex items-center gap-2 justify-center">
            <ShoppingCart className="h-5 w-5" /> Create New Order
          </Link>
        </div>
      </div>

      {/* Alerts */}
      <div className="card flex flex-col gap-3">
        <div className="flex items-center justify-between mb-2">
          <h3 className="dashboard-section-title">Alerts & Notifications</h3>
          <AlertTriangle className="h-5 w-5 text-japanese-red" />
        </div>
        <div className="flex flex-col gap-2">
          <div className="alert-warning">
            <AlertTriangle className="h-5 w-5 text-japanese-red" />
            <div>
              <p className="text-sm font-medium">Low Stock Alert</p>
              <p className="text-xs">SKU ABC-123 is running low on stock</p>
            </div>
          </div>
          <div className="alert-info">
            <Clock className="h-5 w-5" />
            <div>
              <p className="text-sm font-medium">Pending Tasks</p>
              <p className="text-xs">5 tasks are overdue and require attention</p>
            </div>
          </div>
        </div>
      </div>
    </section>
  )
}

export default Dashboard 
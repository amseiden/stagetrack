import React from 'react'
import { BarChart3, Download, Calendar, TrendingUp } from 'lucide-react'

const Reports: React.FC = () => {
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Reports</h1>
          <p className="text-gray-600">Analytics and insights for warehouse operations.</p>
        </div>
        <button className="btn-primary flex items-center">
          <Download className="h-4 w-4 mr-2" />
          Export Report
        </button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        <div className="card">
          <div className="flex items-center">
            <BarChart3 className="h-8 w-8 text-primary-600 mr-3" />
            <div>
              <h3 className="font-medium text-gray-900">Stock Overview</h3>
              <p className="text-sm text-gray-500">Inventory levels and trends</p>
            </div>
          </div>
        </div>

        <div className="card">
          <div className="flex items-center">
            <TrendingUp className="h-8 w-8 text-green-600 mr-3" />
            <div>
              <h3 className="font-medium text-gray-900">Performance Metrics</h3>
              <p className="text-sm text-gray-500">Task completion rates</p>
            </div>
          </div>
        </div>

        <div className="card">
          <div className="flex items-center">
            <Calendar className="h-8 w-8 text-blue-600 mr-3" />
            <div>
              <h3 className="font-medium text-gray-900">Order Analytics</h3>
              <p className="text-sm text-gray-500">Order processing times</p>
            </div>
          </div>
        </div>
      </div>

      <div className="text-center py-12">
        <BarChart3 className="mx-auto h-12 w-12 text-gray-400" />
        <h3 className="mt-2 text-sm font-medium text-gray-900">Reports page coming soon</h3>
        <p className="mt-1 text-sm text-gray-500">
          This page will display analytics and reporting functionality.
        </p>
      </div>
    </div>
  )
}

export default Reports 
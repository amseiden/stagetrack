import React from 'react'
import { Task, TaskPriority, TaskStatus } from '../types'
import { User } from '../types'
import { CheckSquare, Clock, AlertCircle, User as UserIcon } from 'lucide-react'

const STATUS_STYLES: Record<string, string> = {
  Pending: 'bg-yellow-100 text-yellow-800 border-yellow-300 dark:bg-yellow-900/40 dark:text-yellow-200',
  InProgress: 'bg-blue-100 text-blue-800 border-blue-300 dark:bg-blue-900/40 dark:text-blue-200',
  Done: 'bg-green-100 text-green-800 border-green-300 dark:bg-green-900/40 dark:text-green-200',
}

const PRIORITY_COLORS: Record<string, string> = {
  Low: 'text-green-600',
  Medium: 'text-yellow-600',
  High: 'text-orange-600',
  Critical: 'text-red-600',
}

interface TaskCardProps {
  task: Task
  projectName?: string
  assignedUser?: string
}

const TaskCard: React.FC<TaskCardProps> = ({ task, projectName, assignedUser }) => {
  return (
    <div className="card flex flex-col gap-2 hover:shadow-xl transition-shadow cursor-pointer">
      <div className="flex items-center justify-between mb-1">
        <h3 className="font-semibold text-lg truncate" title={task.title}>{task.title}</h3>
        <span className={`px-2 py-0.5 text-xs font-medium rounded-full border ${STATUS_STYLES[task.status] || ''} flex items-center gap-1`}>
          {task.status === 'Done' ? <CheckSquare className="h-3 w-3" /> : task.status === 'InProgress' ? <Clock className="h-3 w-3" /> : <AlertCircle className="h-3 w-3" />} {task.status}
        </span>
      </div>
      <div className="flex items-center gap-2 text-xs text-gray-500 dark:text-gray-300">
        {projectName && <span className="truncate"><span className="font-medium">Project:</span> {projectName}</span>}
        {assignedUser && <span className="flex items-center gap-1"><UserIcon className="h-3 w-3" /> {assignedUser}</span>}
      </div>
      <div className="flex items-center justify-between text-xs mt-1">
        <span className="flex items-center gap-1"><Clock className="h-3 w-3" /> Due: {task.dueDate ? new Date(task.dueDate).toLocaleDateString() : '—'}</span>
        <span className={`font-semibold ${PRIORITY_COLORS[task.priority] || ''}`}>{task.priority}</span>
      </div>
    </div>
  )
}

export default TaskCard 
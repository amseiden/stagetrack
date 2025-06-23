import React from 'react'
import { Task, Project, User } from '../types'
import TaskCard from './TaskCard'
import { CheckSquare } from 'lucide-react'

interface TaskListProps {
  tasks: Task[]
  projects: Project[]
  users: User[]
}

const TaskList: React.FC<TaskListProps> = ({ tasks, projects, users }) => {
  if (!tasks.length) {
    return (
      <div className="text-center py-12">
        <CheckSquare className="mx-auto h-12 w-12 text-gray-400" />
        <h3 className="mt-2 text-lg font-semibold">No tasks found</h3>
        <p className="mt-1 text-sm text-gray-500">Try adjusting your filters or search.</p>
      </div>
    )
  }
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
      {tasks.map(task => {
        const project = projects.find(p => p.id === task.projectId)
        const assignedUser = users.find(u => u.id === task.assignedTo)
        return (
          <TaskCard
            key={task.id}
            task={task}
            projectName={project?.name}
            assignedUser={assignedUser?.username}
          />
        )
      })}
    </div>
  )
}

export default TaskList 
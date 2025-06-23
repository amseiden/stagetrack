import React from 'react'

interface TaskFiltersProps {
  status: string
  onStatusChange: (v: string) => void
  priority: string
  onPriorityChange: (v: string) => void
  project: string
  onProjectChange: (v: string) => void
  search: string
  onSearchChange: (v: string) => void
  projectOptions: { value: string, label: string }[]
}

const TaskFilters: React.FC<TaskFiltersProps> = ({ status, onStatusChange, priority, onPriorityChange, project, onProjectChange, search, onSearchChange, projectOptions }) => {
  return (
    <div className="card flex flex-col gap-4">
      <div className="flex flex-col sm:flex-row gap-4 items-center">
        <div className="flex-1">
          <input
            type="text"
            placeholder="Search tasks..."
            className="input-field w-full"
            value={search}
            onChange={e => onSearchChange(e.target.value)}
          />
        </div>
        <div className="flex gap-2 w-full sm:w-auto">
          <select className="input-field" value={status} onChange={e => onStatusChange(e.target.value)}>
            <option value="">All Statuses</option>
            <option value="Pending">To Do</option>
            <option value="InProgress">In Progress</option>
            <option value="Done">Completed</option>
          </select>
          <select className="input-field" value={priority} onChange={e => onPriorityChange(e.target.value)}>
            <option value="">All Priorities</option>
            <option value="Low">Low</option>
            <option value="Medium">Medium</option>
            <option value="High">High</option>
            <option value="Critical">Critical</option>
          </select>
          <select className="input-field" value={project} onChange={e => onProjectChange(e.target.value)}>
            <option value="">All Projects</option>
            {projectOptions.map(opt => (
              <option key={opt.value} value={opt.value}>{opt.label}</option>
            ))}
          </select>
        </div>
      </div>
    </div>
  )
}

export default TaskFilters 
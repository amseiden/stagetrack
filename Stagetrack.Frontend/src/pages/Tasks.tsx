import React, { useEffect, useState } from 'react'
import { Plus } from 'lucide-react'
import { getTasks, getProjects, getUsers } from '../services/api'
import { Task, Project, User } from '../types'
import TaskList from '../components/TaskList'
import TaskFilters from '../components/TaskFilters'

const Tasks: React.FC = () => {
  const [tasks, setTasks] = useState<Task[]>([])
  const [projects, setProjects] = useState<Project[]>([])
  const [users, setUsers] = useState<User[]>([])
  const [loading, setLoading] = useState(true)
  const [status, setStatus] = useState('')
  const [priority, setPriority] = useState('')
  const [project, setProject] = useState('')
  const [search, setSearch] = useState('')
  const [sort, setSort] = useState('dueDate')
  const [sortDir, setSortDir] = useState<'asc' | 'desc'>('asc')

  useEffect(() => {
    fetchAll()
  }, [])

  const fetchAll = async () => {
    setLoading(true)
    const [tasks, projects, users] = await Promise.all([
      getTasks(),
      getProjects(),
      getUsers()
    ])
    setTasks(tasks)
    setProjects(projects)
    setUsers(users)
    setLoading(false)
  }

  // Filtering
  let filtered = tasks.filter(t =>
    (!status || t.status === status) &&
    (!priority || t.priority === priority) &&
    (!project || t.projectId === project) &&
    (!search || t.title.toLowerCase().includes(search.toLowerCase()) || (t.description?.toLowerCase().includes(search.toLowerCase())))
  )

  // Sorting
  filtered = filtered.sort((a, b) => {
    if (sort === 'dueDate') {
      const aDate = a.dueDate ? new Date(a.dueDate).getTime() : 0
      const bDate = b.dueDate ? new Date(b.dueDate).getTime() : 0
      return sortDir === 'asc' ? aDate - bDate : bDate - aDate
    }
    if (sort === 'priority') {
      const order = ['Low', 'Medium', 'High', 'Critical']
      return sortDir === 'asc'
        ? order.indexOf(a.priority) - order.indexOf(b.priority)
        : order.indexOf(b.priority) - order.indexOf(a.priority)
    }
    return 0
  })

  return (
    <section className="flex flex-col gap-8 w-full">
      {/* Header */}
      <header className="flex flex-col gap-1 pt-2 pb-4 border-b border-japanese-brown dark:border-japanese-brown">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold text-japanese-charcoal dark:text-japanese-beige">Tasks</h1>
            <p className="text-base text-japanese-brown dark:text-japanese-beige/80">Track and manage warehouse tasks and assignments.</p>
          </div>
          <button className="btn-primary flex items-center" onClick={() => {/* TODO: navigate to create task form */}}>
            <Plus className="h-4 w-4 mr-2" />
            New Task
          </button>
        </div>
      </header>

      {/* Filters */}
      <TaskFilters
        status={status}
        onStatusChange={setStatus}
        priority={priority}
        onPriorityChange={setPriority}
        project={project}
        onProjectChange={setProject}
        search={search}
        onSearchChange={setSearch}
        projectOptions={projects.map(p => ({ value: p.id, label: p.name }))}
      />

      {/* Sort controls */}
      <div className="flex items-center gap-2 justify-end px-2">
        <label className="text-xs font-medium">Sort by:</label>
        <select className="input-field w-32" value={sort} onChange={e => setSort(e.target.value)}>
          <option value="dueDate">Due Date</option>
          <option value="priority">Priority</option>
        </select>
        <button
          className="btn-secondary px-2 py-1"
          onClick={() => setSortDir(d => (d === 'asc' ? 'desc' : 'asc'))}
          aria-label="Toggle sort direction"
        >
          {sortDir === 'asc' ? '↑' : '↓'}
        </button>
      </div>

      {/* Task List */}
      {loading ? (
        <div className="flex justify-center items-center py-12">
          <svg className="animate-spin h-8 w-8 text-accent" fill="none" viewBox="0 0 24 24"><circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle><path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8z"></path></svg>
        </div>
      ) : (
        <TaskList tasks={filtered} projects={projects} users={users} />
      )}
    </section>
  )
}

export default Tasks 
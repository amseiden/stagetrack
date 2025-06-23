import React, { useEffect, useState } from 'react'
import { FolderOpen, Plus, Search, Filter, Loader2, Info, Edit, Trash2 } from 'lucide-react'
import { getProjects, createProject, CreateProjectDto } from '../services/api'
import { Project } from '../types'
import toast from 'react-hot-toast'

const STATUS_COLORS: Record<string, string> = {
  Draft: 'border border-yellow-400 text-yellow-700 bg-yellow-100 dark:bg-yellow-900/40',
  InProgress: 'border border-blue-400 text-blue-700 bg-blue-100 dark:bg-blue-900/40',
  OnHold: 'border border-gray-400 text-gray-700 bg-gray-100 dark:bg-gray-900/40',
  Completed: 'border border-green-400 text-green-700 bg-green-100 dark:bg-green-900/40',
  Cancelled: 'border border-red-400 text-red-700 bg-red-100 dark:bg-red-900/40',
}

const Projects: React.FC = () => {
  const [projects, setProjects] = useState<Project[]>([])
  const [loading, setLoading] = useState(true)
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState('')
  const [showCreate, setShowCreate] = useState(false)
  const [creating, setCreating] = useState(false)
  const [form, setForm] = useState<CreateProjectDto>({ name: '', description: '', ecosystemId: '', systemId: '' })
  const [formError, setFormError] = useState<string | null>(null)
  const [selected, setSelected] = useState<Project | null>(null)

  useEffect(() => {
    fetchProjects()
  }, [])

  const fetchProjects = async () => {
    setLoading(true)
    try {
      const data = await getProjects()
      setProjects(data)
    } catch (e) {
      toast.error('Failed to load projects')
    }
    setLoading(false)
  }

  const filtered = projects.filter(p =>
    (!statusFilter || p.status === statusFilter) &&
    (!search || p.name.toLowerCase().includes(search.toLowerCase()))
  )

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault()
    setFormError(null)
    if (!form.name.trim()) {
      setFormError('Project name is required')
      return
    }
    setCreating(true)
    try {
      await createProject(form)
      setShowCreate(false)
      setForm({ name: '', description: '', ecosystemId: '', systemId: '' })
      toast.success('Project created!')
      fetchProjects()
    } catch (e: any) {
      setFormError(e?.response?.data?.message || 'Failed to create project')
    }
    setCreating(false)
  }

  return (
    <section className="flex flex-col gap-8 w-full">
      {/* Header */}
      <header className="flex flex-col gap-1 pt-2 pb-4 border-b border-japanese-brown dark:border-japanese-brown">
        <h1 className="text-3xl font-bold text-japanese-charcoal dark:text-japanese-beige">Projects</h1>
        <p className="text-base text-japanese-brown dark:text-japanese-beige/80">Manage your warehouse projects and logistics operations.</p>
      </header>

      {/* Filters and Search */}
      <div className="card flex flex-col gap-4">
        <div className="flex flex-col sm:flex-row gap-4">
          <div className="flex-1">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 text-japanese-brown dark:text-japanese-beige/60" />
              <input
                type="text"
                placeholder="Search projects..."
                className="input-field pl-10"
                value={search}
                onChange={e => setSearch(e.target.value)}
              />
            </div>
          </div>
          <div className="flex gap-2 items-center">
            <select
              className="input-field w-36"
              value={statusFilter}
              onChange={e => setStatusFilter(e.target.value)}
            >
              <option value="">All Statuses</option>
              <option value="Draft">Draft</option>
              <option value="InProgress">In Progress</option>
              <option value="OnHold">On Hold</option>
              <option value="Completed">Completed</option>
              <option value="Cancelled">Cancelled</option>
            </select>
            <button className="btn-primary flex items-center" onClick={() => setShowCreate(true)}>
              <Plus className="h-4 w-4 mr-2" />
              New Project
            </button>
          </div>
        </div>
      </div>

      {/* Projects Grid */}
      {loading ? (
        <div className="flex justify-center items-center py-12">
          <Loader2 className="animate-spin h-8 w-8 text-accent" />
        </div>
      ) : filtered.length === 0 ? (
        <div className="text-center py-12">
          <FolderOpen className="mx-auto h-12 w-12 text-japanese-khaki dark:text-japanese-beige/40" />
          <h3 className="mt-2 text-lg font-semibold text-japanese-charcoal dark:text-japanese-beige">No projects found</h3>
          <p className="mt-1 text-sm text-japanese-brown dark:text-japanese-beige/80">
            Get started by creating a new project.
          </p>
          <div className="mt-6">
            <button className="btn-primary flex items-center justify-center mx-auto" onClick={() => setShowCreate(true)}>
              <Plus className="h-4 w-4 mr-2" />
              New Project
            </button>
          </div>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {filtered.map((project) => (
            <div
              key={project.id}
              className="card group transition-shadow cursor-pointer hover:shadow-2xl hover:-translate-y-1 duration-200"
              onClick={() => setSelected(project)}
            >
              <div className="flex items-start justify-between mb-3">
                <div className="flex items-center gap-2">
                  <FolderOpen className="h-6 w-6 text-japanese-khaki dark:text-japanese-beige/80" />
                  <h3 className="font-semibold text-japanese-charcoal dark:text-japanese-beige text-lg">{project.name}</h3>
                </div>
                <span className={`flex items-center gap-1 px-2 py-0.5 text-xs font-medium rounded-full shadow-sm ${STATUS_COLORS[project.status] || ''}`}>
                  {project.status}
                </span>
              </div>
              <p className="text-sm text-japanese-brown dark:text-japanese-beige/80 mb-4 line-clamp-2">
                {project.description}
              </p>
              <div className="flex items-center justify-between text-xs text-japanese-brown dark:text-japanese-beige/60">
                <span>Created: {new Date(project.createdAt).toLocaleDateString()}</span>
                <span>ID: {project.id.slice(0, 8)}...</span>
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Create Project Modal */}
      {showCreate && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <div className="card w-full max-w-md relative">
            <button className="absolute top-3 right-3 text-gray-400 hover:text-accent" onClick={() => setShowCreate(false)}>
              <svg xmlns="http://www.w3.org/2000/svg" className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" /></svg>
            </button>
            <h2 className="text-xl font-bold mb-4">Create New Project</h2>
            <form className="flex flex-col gap-4" onSubmit={handleCreate}>
              <div>
                <label className="block text-sm font-medium mb-1">Project Name</label>
                <input
                  className="input-field"
                  value={form.name}
                  onChange={e => setForm({ ...form, name: e.target.value })}
                  required
                  maxLength={100}
                />
              </div>
              <div>
                <label className="block text-sm font-medium mb-1">Description</label>
                <textarea
                  className="input-field"
                  value={form.description}
                  onChange={e => setForm({ ...form, description: e.target.value })}
                  rows={3}
                  maxLength={500}
                />
              </div>
              <div className="flex gap-2">
                <div className="flex-1">
                  <label className="block text-sm font-medium mb-1">Ecosystem ID</label>
                  <input
                    className="input-field"
                    value={form.ecosystemId}
                    onChange={e => setForm({ ...form, ecosystemId: e.target.value })}
                  />
                </div>
                <div className="flex-1">
                  <label className="block text-sm font-medium mb-1">System ID</label>
                  <input
                    className="input-field"
                    value={form.systemId}
                    onChange={e => setForm({ ...form, systemId: e.target.value })}
                  />
                </div>
              </div>
              {formError && <div className="alert-warning flex items-center gap-2"><Info className="h-4 w-4" /> {formError}</div>}
              <button className="btn-primary w-full flex items-center justify-center" type="submit" disabled={creating}>
                {creating ? <Loader2 className="animate-spin h-5 w-5 mr-2" /> : <Plus className="h-4 w-4 mr-2" />}
                {creating ? 'Creating...' : 'Create Project'}
              </button>
            </form>
          </div>
        </div>
      )}

      {/* Project Detail Modal */}
      {selected && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <div className="card w-full max-w-lg relative">
            <button className="absolute top-3 right-3 text-gray-400 hover:text-accent" onClick={() => setSelected(null)}>
              <svg xmlns="http://www.w3.org/2000/svg" className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" /></svg>
            </button>
            <h2 className="text-xl font-bold mb-2 flex items-center gap-2">
              <FolderOpen className="h-6 w-6" /> {selected.name}
            </h2>
            <div className="mb-2 flex items-center gap-2">
              <span className={`flex items-center gap-1 px-2 py-0.5 text-xs font-medium rounded-full shadow-sm ${STATUS_COLORS[selected.status] || ''}`}>
                {selected.status}
              </span>
              <span className="text-xs text-gray-400">ID: {selected.id}</span>
            </div>
            <div className="mb-4 text-sm text-japanese-brown dark:text-japanese-beige/80">
              {selected.description || <span className="italic text-gray-400">No description</span>}
            </div>
            <div className="grid grid-cols-2 gap-2 text-xs">
              <div><span className="font-medium">Ecosystem ID:</span> {selected.ecosystemId || <span className="text-gray-400">—</span>}</div>
              <div><span className="font-medium">System ID:</span> {selected.systemId || <span className="text-gray-400">—</span>}</div>
              <div><span className="font-medium">Created:</span> {new Date(selected.createdAt).toLocaleString()}</div>
            </div>
            <div className="flex gap-2 mt-6">
              <button className="btn-secondary flex items-center gap-2" disabled><Edit className="h-4 w-4" /> Edit</button>
              <button className="btn-secondary flex items-center gap-2" disabled><Trash2 className="h-4 w-4" /> Delete</button>
            </div>
          </div>
        </div>
      )}
    </section>
  )
}

export default Projects 
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { http } from '../../api/http'
import { useState } from 'react'
import { AppShell } from '../../components/AppShell'
import { Search, Plus, Edit, Trash2, Car } from 'lucide-react'
import { CustomerFormModal, type CustomerDto } from './CustomerFormModal'
import { CustomerVehiclesModal } from './CustomerVehiclesModal'

type Paged<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export function CustomersPage() {
  const qc = useQueryClient()
  const [search, setSearch] = useState('')
  const [isModalOpen, setIsModalOpen] = useState(false)
  const [editingCustomer, setEditingCustomer] = useState<CustomerDto | null>(null)
  
  const [viewingVehiclesFor, setViewingVehiclesFor] = useState<CustomerDto | null>(null)

  const { data, isLoading, error } = useQuery({
    queryKey: ['customers', search],
    queryFn: async () => {
      const res = await http.get<Paged<CustomerDto>>('/customers', { params: { page: 1, pageSize: 20, search } })
      return res.data
    },
  })

  const deleteMutation = useMutation({
    mutationFn: async (id: string) => {
      await http.delete(`/customers/${id}`)
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['customers'] })
    }
  })

  const handleEdit = (customer: CustomerDto) => {
    setEditingCustomer(customer)
    setIsModalOpen(true)
  }

  const handleCreate = () => {
    setEditingCustomer(null)
    setIsModalOpen(true)
  }

  const handleDelete = (id: string) => {
    if (confirm('Are you sure you want to delete this customer?')) {
      deleteMutation.mutate(id)
    }
  }

  const count = data?.totalCount ?? 0

  return (
    <AppShell pageTitle="Customers">
      <div className="page-header">
        <div className="page-header-left">
          <h2 className="page-title">Customers</h2>
          <p className="page-subtitle">
            {isLoading ? 'Loading...' : `${count} customer${count !== 1 ? 's' : ''} registered`}
          </p>
        </div>
        <div className="page-actions">
          <div className="input-icon-wrapper">
            <Search className="input-icon" />
            <input
              className="input input-sm"
              placeholder="Search name / mobile..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>
          <button
            className="btn btn-primary btn-sm"
            onClick={handleCreate}
          >
            <Plus size={14} />
            Add Customer
          </button>
        </div>
      </div>

      {error ? <div className="error-banner"><span>⚠</span> Failed to load customers.</div> : null}

      <div className="table-wrapper animate-in">
        <div className="table-scroll">
          <table className="table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Mobile</th>
                <th>Email</th>
                <th>Address</th>
                <th style={{ textAlign: 'right' }}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={5} className="table-empty">
                    <span className="shimmer shimmer-text" style={{ width: '120px' }} />
                  </td>
                </tr>
              ) : (data?.items ?? []).length === 0 ? (
                <tr>
                  <td colSpan={5} className="table-empty">No customers found</td>
                </tr>
              ) : (
                (data?.items ?? []).map((c) => (
                  <tr key={c.id}>
                    <td style={{ color: 'var(--color-text-primary)', fontWeight: 600 }}>{c.name}</td>
                    <td style={{ fontFamily: 'var(--font-mono)', fontSize: 'var(--text-sm)' }}>{c.mobileNumber}</td>
                    <td>{c.email ?? '—'}</td>
                    <td>{c.address ?? '—'}</td>
                    <td style={{ textAlign: 'right' }}>
                      <div style={{ display: 'flex', gap: 'var(--space-2)', justifyContent: 'flex-end' }}>
                        <button className="btn btn-sm btn-info" style={{ background: 'var(--info-50)', color: 'var(--info-600)', borderColor: 'var(--info-200)' }} onClick={() => setViewingVehiclesFor(c)} title="View Vehicles">
                          <Car size={16} />
                        </button>
                        <button className="btn btn-sm btn-secondary" onClick={() => handleEdit(c)} title="Edit">
                          <Edit size={16} />
                        </button>
                        <button className="btn btn-sm btn-danger" onClick={() => handleDelete(c.id)} title="Delete">
                          <Trash2 size={16} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>

      <CustomerFormModal 
        isOpen={isModalOpen} 
        onClose={() => setIsModalOpen(false)} 
        customer={editingCustomer} 
      />

      <CustomerVehiclesModal
        isOpen={!!viewingVehiclesFor}
        onClose={() => setViewingVehiclesFor(null)}
        customerId={viewingVehiclesFor?.id || ''}
        customerName={viewingVehiclesFor?.name || ''}
      />
    </AppShell>
  )
}

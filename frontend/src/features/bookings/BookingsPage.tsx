import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { http } from '../../api/http'
import { AppShell } from '../../components/AppShell'
import { Search, Plus, Edit, Trash2, ArrowRightCircle } from 'lucide-react'
import { BookingFormModal, type BookingDto } from './BookingFormModal'

type Paged<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

/* Status: 1=Pending, 2=InProgress, 3=Completed, 4=Cancelled */
function StatusBadge({ status }: { status: number }) {
  const map: Record<number, { label: string; cls: string }> = {
    1: { label: 'Pending', cls: 'badge-warning' },
    2: { label: 'In Progress', cls: 'badge-info' },
    3: { label: 'Completed', cls: 'badge-success' },
    4: { label: 'Cancelled', cls: 'badge-error' },
  }
  const info = map[status] ?? { label: `Status ${status}`, cls: 'badge-neutral' }
  return (
    <span className={`badge ${info.cls}`}>
      <span className="badge-dot" />
      {info.label}
    </span>
  )
}

/* ServiceType Enum 1-7 */
function serviceTypeLabel(t: number): string {
  const labels: Record<number, string> = {
    1: 'Maintenance',
    2: 'Repair',
    3: 'Inspection',
    4: 'Wash',
    5: 'Bodywork',
    6: 'Electrical',
    7: 'Other',
  }
  return labels[t] ?? `Type ${t}`
}

export function BookingsPage() {
  const qc = useQueryClient()
  const [vehicleNumber, setVehicleNumber] = useState('')
  const [isModalOpen, setIsModalOpen] = useState(false)
  const [editingBooking, setEditingBooking] = useState<BookingDto | null>(null)

  const { data, isLoading, error } = useQuery({
    queryKey: ['bookings', vehicleNumber],
    queryFn: async () => {
      const res = await http.get<Paged<BookingDto>>('/bookings', {
        params: { page: 1, pageSize: 20, vehicleNumber: vehicleNumber || undefined },
      })
      return res.data
    },
  })

  const deleteMutation = useMutation({
    mutationFn: async (id: string) => {
      await http.delete(`/bookings/${id}`)
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['bookings'] })
    }
  })

  const convertMutation = useMutation({
    mutationFn: async (id: string) => {
      await http.post(`/bookings/${id}/convert-to-service`)
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['bookings'] })
      alert('Booking successfully converted to Service History!')
    }
  })

  const handleCreate = () => {
    setEditingBooking(null)
    setIsModalOpen(true)
  }

  const handleEdit = (b: BookingDto) => {
    setEditingBooking(b)
    setIsModalOpen(true)
  }

  const handleDelete = (id: string) => {
    if (confirm('Are you sure you want to delete this booking?')) {
      deleteMutation.mutate(id)
    }
  }

  const handleConvert = (id: string) => {
    if (confirm('Convert this booking into a Service History record?')) {
      convertMutation.mutate(id)
    }
  }

  const count = data?.totalCount ?? 0

  return (
    <AppShell pageTitle="Bookings">
      <div className="page-header">
        <div className="page-header-left">
          <h2 className="page-title">Bookings</h2>
          <p className="page-subtitle">
            {isLoading ? 'Loading...' : `${count} booking${count !== 1 ? 's' : ''} found`}
          </p>
        </div>
        <div className="page-actions">
          <div className="input-icon-wrapper">
            <Search className="input-icon" />
            <input
              className="input input-sm"
              placeholder="Filter by vehicle no..."
              value={vehicleNumber}
              onChange={(e) => setVehicleNumber(e.target.value)}
            />
          </div>
          <button
            className="btn btn-primary btn-sm"
            onClick={handleCreate}
          >
            <Plus size={14} />
            Add Booking
          </button>
        </div>
      </div>

      {error ? <div className="error-banner"><span>⚠</span> Failed to load bookings.</div> : null}

      <div className="table-wrapper animate-in">
        <div className="table-scroll">
          <table className="table">
            <thead>
              <tr>
                <th>Vehicle</th>
                <th>Date</th>
                <th>Status</th>
                <th>Service Type</th>
                <th>Notes</th>
                <th style={{ textAlign: 'right' }}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={6} className="table-empty">
                    <span className="shimmer shimmer-text" style={{ width: '120px' }} />
                  </td>
                </tr>
              ) : (data?.items ?? []).length === 0 ? (
                <tr>
                  <td colSpan={6} className="table-empty">No bookings found</td>
                </tr>
              ) : (
                (data?.items ?? []).map((b) => (
                  <tr key={b.id}>
                    <td style={{ color: 'var(--color-text-primary)', fontWeight: 600, fontFamily: 'var(--font-mono)' }}>
                      {b.vehicleNumber}
                    </td>
                    <td>
                      {new Date(b.bookingDate).toLocaleDateString(undefined, {
                        year: 'numeric',
                        month: 'short',
                        day: 'numeric',
                      })}
                    </td>
                    <td><StatusBadge status={b.status} /></td>
                    <td>{serviceTypeLabel(b.serviceType)}</td>
                    <td style={{ maxWidth: '220px', overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                      {b.notes ?? '—'}
                    </td>
                    <td style={{ textAlign: 'right' }}>
                      <div style={{ display: 'flex', gap: 'var(--space-2)', justifyContent: 'flex-end' }}>
                        <button 
                          className="btn btn-sm btn-info" 
                          style={{ background: 'var(--info-50)', color: 'var(--info-600)', borderColor: 'var(--info-200)' }}
                          onClick={() => handleConvert(b.id)} 
                          title="Convert to Service"
                        >
                          <ArrowRightCircle size={16} /> Convert
                        </button>
                        <button className="btn btn-sm btn-secondary" onClick={() => handleEdit(b)} title="Edit">
                          <Edit size={16} />
                        </button>
                        <button className="btn btn-sm btn-danger" onClick={() => handleDelete(b.id)} title="Delete">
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

      <BookingFormModal 
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        booking={editingBooking}
      />
    </AppShell>
  )
}

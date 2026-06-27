import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import axios from 'axios'
import { http } from '../../api/http'
import { AppShell } from '../../components/AppShell'
import { Search, History, Plus, Edit, Trash2, Phone } from 'lucide-react'
import { VehicleHistoryModal } from './VehicleHistoryModal'
import { VehicleFormModal, type VehicleDto } from './VehicleFormModal'
import { useQueryClient, useMutation } from '@tanstack/react-query'

const RETELL_API_KEY = 'key_a40bd137745cf67ca563f10bc085'
const RETELL_FROM_NUMBER = '+15073796958'
const RETELL_AGENT_ID = 'agent_c9457b697d88df149db7ffa68a'
type Paged<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export function VehiclesPage() {
  const qc = useQueryClient()
  const [search, setSearch] = useState('')
  const [selectedVehicle, setSelectedVehicle] = useState<string | null>(null)
  
  const [isModalOpen, setIsModalOpen] = useState(false)
  const [editingVehicle, setEditingVehicle] = useState<VehicleDto | null>(null)
  const [callingVehicleId, setCallingVehicleId] = useState<string | null>(null)

  const handleCall = async (v: VehicleDto) => {
    if (!v.customerMobileNumber) {
      alert('No mobile number available for this customer.')
      return
    }
    setCallingVehicleId(v.id)
    try {
      await axios.post(
        'https://api.retellai.com/v2/create-phone-call',
        {
          from_number: RETELL_FROM_NUMBER,
          to_number: `+91${v.customerMobileNumber}`,
          agent_id: RETELL_AGENT_ID,
          retell_llm_dynamic_variables: {
            customer_mobile: v.customerMobileNumber,
          },
        },
        {
          headers: {
            Authorization: `Bearer ${RETELL_API_KEY}`,
            'Content-Type': 'application/json',
          },
        }
      )
      alert(`Call initiated to ${v.customerName} (${v.customerMobileNumber})`)
    } catch {
      alert('Failed to initiate call. Please try again.')
    } finally {
      setCallingVehicleId(null)
    }
  }

  const { data, isLoading, error } = useQuery({
    queryKey: ['vehicles', search],
    queryFn: async () => {
      const res = await http.get<Paged<VehicleDto>>('/vehicles', { params: { page: 1, pageSize: 20, search } })
      return res.data
    },
  })

  const deleteMutation = useMutation({
    mutationFn: async (id: string) => {
      await http.delete(`/vehicles/${id}`)
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['vehicles'] })
    }
  })

  const handleCreate = () => {
    setEditingVehicle(null)
    setIsModalOpen(true)
  }

  const handleEdit = (v: VehicleDto) => {
    setEditingVehicle(v)
    setIsModalOpen(true)
  }

  const handleDelete = (id: string) => {
    if (confirm('Are you sure you want to delete this vehicle?')) {
      deleteMutation.mutate(id)
    }
  }

  const count = data?.totalCount ?? 0

  return (
    <AppShell pageTitle="Vehicles">
      <div className="page-header">
        <div className="page-header-left">
          <h2 className="page-title">Vehicles</h2>
          <p className="page-subtitle">
            {isLoading ? 'Loading...' : `${count} vehicle${count !== 1 ? 's' : ''} registered`}
          </p>
        </div>
        <div className="page-actions">
          <div className="input-icon-wrapper">
            <Search className="input-icon" />
            <input
              className="input input-sm"
              placeholder="Search vehicle / brand..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>
          <button
            className="btn btn-primary btn-sm"
            onClick={handleCreate}
          >
            <Plus size={14} />
            Add Vehicle
          </button>
        </div>
      </div>

      {error ? <div className="error-banner"><span>⚠</span> Failed to load vehicles.</div> : null}

      <div className="table-wrapper animate-in">
        <div className="table-scroll">
          <table className="table">
            <thead>
              <tr>
                <th>Vehicle No</th>
                <th>Brand</th>
                <th>Model</th>
                <th>Year</th>
                <th>Fuel</th>
                <th>Customer</th>
                <th>Mobile</th>
                <th style={{ textAlign: 'right' }}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={8} className="table-empty">
                    <span className="shimmer shimmer-text" style={{ width: '120px' }} />
                  </td>
                </tr>
              ) : (data?.items ?? []).length === 0 ? (
                <tr>
                  <td colSpan={8} className="table-empty">No vehicles found</td>
                </tr>
              ) : (
                (data?.items ?? []).map((v) => (
                  <tr key={v.id}>
                    <td style={{ color: 'var(--color-text-primary)', fontWeight: 600, fontFamily: 'var(--font-mono)' }}>
                      {v.vehicleNumber}
                    </td>
                    <td style={{ fontWeight: 500 }}>{v.brand}</td>
                    <td>{v.model}</td>
                    <td>{v.year ?? '—'}</td>
                    <td>{v.fuelType ?? '—'}</td>
                    <td>{v.customerName}</td>
                    <td style={{ fontFamily: 'var(--font-mono)', fontSize: 'var(--text-sm)' }}>{v.customerMobileNumber}</td>
                    <td style={{ textAlign: 'right' }}>
                      <div style={{ display: 'flex', gap: 'var(--space-2)', justifyContent: 'flex-end' }}>
                        <button
                          className="btn btn-sm btn-secondary"
                          onClick={() => setSelectedVehicle(v.vehicleNumber)}
                          title="View Service History"
                        >
                          <History size={16} />
                        </button>
                        <button
                          className="btn btn-sm btn-secondary"
                          onClick={() => handleCall(v)}
                          title="Call Customer"
                          disabled={callingVehicleId === v.id}
                          style={{ color: 'var(--color-success, #16a34a)' }}
                        >
                          <Phone size={16} />
                        </button>
                        <button className="btn btn-sm btn-secondary" onClick={() => handleEdit(v)} title="Edit">
                          <Edit size={16} />
                        </button>
                        <button className="btn btn-sm btn-danger" onClick={() => handleDelete(v.id)} title="Delete">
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

      {selectedVehicle && (
        <VehicleHistoryModal 
          vehicleNumber={selectedVehicle} 
          onClose={() => setSelectedVehicle(null)} 
        />
      )}

      <VehicleFormModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        vehicle={editingVehicle}
      />
    </AppShell>
  )
}

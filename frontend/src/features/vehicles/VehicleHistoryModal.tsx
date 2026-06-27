import { useQuery } from '@tanstack/react-query'
import { http } from '../../api/http'
import { X, Calendar, Plus, FileText, Download } from 'lucide-react'
import { useState } from 'react'
import { ServiceHistoryFormModal } from './ServiceHistoryFormModal'

const SERVICE_TYPE_MAP: Record<number, string> = {
  1: 'Maintenance',
  2: 'Repair',
  3: 'Inspection',
  4: 'Wash',
  5: 'Bodywork',
  6: 'Electrical',
  7: 'Other',
}

type ServicePartItemDto = {
  id: string
  partName: string
  quantity: number
  unitPrice: number
  lineTotal: number
}

type ServiceHistoryDto = {
  id: string
  vehicleId: string
  vehicleNumber: string
  serviceDate: string
  odometerKm?: number | null
  serviceType: number
  workDescription?: string | null
  laborCost: number
  partsCost: number
  totalCost: number
  nextServiceDate?: string | null
  nextServiceKm?: number | null
  technicianName?: string | null
  partsUsed?: ServicePartItemDto[] | null
}

type Paged<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

interface VehicleHistoryModalProps {
  vehicleNumber: string
  onClose: () => void
}

export function VehicleHistoryModal({ vehicleNumber, onClose }: VehicleHistoryModalProps) {
  const [isAddOpen, setIsAddOpen] = useState(false)
  const [downloadingInvoice, setDownloadingInvoice] = useState<string | null>(null)

  const { data, isLoading, error } = useQuery({
    queryKey: ['service-history', vehicleNumber],
    queryFn: async () => {
      // Find the vehicle id first to pass to Add Service if needed, but we might just fetch service history 
      const res = await http.get<Paged<ServiceHistoryDto>>(`/services/by-vehicle/${vehicleNumber}`, {
        params: { page: 1, pageSize: 50 },
      })
      return res.data
    },
  })

  const generateInvoice = async (serviceId: string) => {
    try {
      setDownloadingInvoice(serviceId)
      // 1. Generate/Get invoice
      const invRes = await http.post(`/invoices/from-service/${serviceId}`, { taxRatePercent: 18 })
      const invoiceId = invRes.data.id

      // 2. Download PDF
      const pdfRes = await http.get(`/invoices/${invoiceId}/pdf`, { responseType: 'blob' })
      const url = window.URL.createObjectURL(new Blob([pdfRes.data]))
      const link = document.createElement('a')
      link.href = url
      link.setAttribute('download', `Invoice-${invRes.data.invoiceNo || invoiceId}.pdf`)
      document.body.appendChild(link)
      link.click()
      link.parentNode?.removeChild(link)
    } catch (err) {
      alert('Failed to generate or download invoice. It may already exist or service data is invalid.')
    } finally {
      setDownloadingInvoice(null)
    }
  }

  // Find vehicleId from first item to pass to Add Service modal
  const existingVehicleId = data?.items?.[0]?.vehicleId ?? ''

  return (
    <>
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-content animate-in" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h3 style={{ fontSize: 'var(--text-lg)', fontWeight: 700 }}>
            History: {vehicleNumber}
          </h3>
          <div style={{ display: 'flex', gap: 'var(--space-2)' }}>
            <button className="btn btn-sm btn-primary" onClick={() => setIsAddOpen(true)}>
              <Plus size={16} /> Add Service
            </button>
            <button className="close-btn" onClick={onClose}><X size={20} /></button>
          </div>
        </div>
        <div className="modal-body">
          {isLoading && (
            <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-4)' }}>
              <div className="shimmer shimmer-text" style={{ width: '100%', height: '80px', borderRadius: 'var(--radius-lg)' }} />
              <div className="shimmer shimmer-text" style={{ width: '100%', height: '80px', borderRadius: 'var(--radius-lg)' }} />
            </div>
          )}
          
          {error && <div className="error-banner">Failed to load service history.</div>}
          
          {!isLoading && !error && data?.items && data.items.length === 0 && (
             <div style={{ textAlign: 'center', padding: 'var(--space-8)', color: 'var(--color-text-muted)' }}>
               No service history found for this vehicle.
             </div>
          )}

          {!isLoading && !error && data?.items && data.items.length > 0 && (
            <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-4)' }}>
              {data.items.map(history => (
                <div key={history.id} className="card" style={{ padding: 'var(--space-4)' }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 'var(--space-3)' }}>
                    <div style={{ display: 'flex', gap: 'var(--space-2)', alignItems: 'center' }}>
                      <Calendar size={16} color="var(--color-text-muted)" />
                      <span style={{ fontWeight: 600 }}>{new Date(history.serviceDate).toLocaleDateString()}</span>
                      <span className="badge badge-info">
                        <span className="badge-dot"></span>
                        {SERVICE_TYPE_MAP[history.serviceType] || 'Service'}
                      </span>
                    </div>
                    <div style={{ fontWeight: 700, color: 'var(--primary-600)' }}>
                      ₹{history.totalCost.toFixed(2)}
                    </div>
                  </div>
                  
                  {history.workDescription && (
                    <p style={{ fontSize: 'var(--text-sm)', marginBottom: 'var(--space-3)', color: 'var(--color-text-secondary)' }}>
                      {history.workDescription}
                    </p>
                  )}
                  
                  <div style={{ display: 'flex', flexWrap: 'wrap', gap: 'var(--space-4)', fontSize: 'var(--text-xs)', color: 'var(--color-text-muted)', borderTop: '1px solid var(--gray-100)', paddingTop: 'var(--space-3)' }}>
                    {history.odometerKm != null && <span><strong style={{ color: 'var(--gray-600)' }}>Odo:</strong> {history.odometerKm} km</span>}
                    {history.technicianName && <span><strong style={{ color: 'var(--gray-600)' }}>Tech:</strong> {history.technicianName}</span>}
                    <span><strong style={{ color: 'var(--gray-600)' }}>Parts:</strong> ₹{history.partsCost.toFixed(2)}</span>
                    <span><strong style={{ color: 'var(--gray-600)' }}>Labor:</strong> ₹{history.laborCost.toFixed(2)}</span>
                  </div>

                  <div style={{ marginTop: 'var(--space-3)', display: 'flex', justifyContent: 'flex-end', borderTop: '1px solid var(--gray-100)', paddingTop: 'var(--space-3)' }}>
                    <button 
                      className="btn btn-sm btn-secondary"
                      onClick={() => generateInvoice(history.id)}
                      disabled={downloadingInvoice === history.id}
                    >
                      {downloadingInvoice === history.id ? <Download size={14} className="animate-spin" /> : <FileText size={14} />} 
                      {downloadingInvoice === history.id ? 'Generating...' : 'Invoice PDF'}
                    </button>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>

    {isAddOpen && existingVehicleId && (
      <ServiceHistoryFormModal 
        isOpen={isAddOpen}
        onClose={() => setIsAddOpen(false)}
        vehicleId={existingVehicleId}
        vehicleNumber={vehicleNumber}
      />
    )}
    </>
  )
}

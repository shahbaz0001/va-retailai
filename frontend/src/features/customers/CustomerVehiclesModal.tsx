import { useQuery } from '@tanstack/react-query'
import { http } from '../../api/http'
import { Modal } from '../../components/Modal'
import { type VehicleDto } from '../vehicles/VehicleFormModal'

export type Paged<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

interface Props {
  isOpen: boolean
  onClose: () => void
  customerId: string
  customerName: string
}

export function CustomerVehiclesModal({ isOpen, onClose, customerId, customerName }: Props) {
  const { data, isLoading, error } = useQuery({
    queryKey: ['customer-vehicles', customerId],
    queryFn: async () => {
      const res = await http.get<Paged<VehicleDto> | VehicleDto[]>(`/customers/${customerId}/vehicles`)
      return res.data
    },
    enabled: isOpen && !!customerId
  })

  const vehiclesList = Array.isArray(data) ? data : (data?.items ?? [])

  return (
    <Modal
      title={`Vehicles: ${customerName}`}
      isOpen={isOpen}
      onClose={onClose}
      maxWidth="700px"
    >
      <div className="table-wrapper animate-in" style={{ marginTop: 0 }}>
        {error ? <div className="error-banner">Failed to load vehicles</div> : null}
        <div className="table-scroll" style={{ maxHeight: '400px' }}>
          <table className="table">
            <thead>
              <tr>
                <th>Vehicle No</th>
                <th>Brand</th>
                <th>Model</th>
                <th>Year</th>
                <th>Fuel</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={5} className="table-empty">
                    <span className="shimmer shimmer-text" style={{ width: '120px' }} />
                  </td>
                </tr>
              ) : vehiclesList.length === 0 ? (
                <tr>
                  <td colSpan={5} className="table-empty">No vehicles found for this customer</td>
                </tr>
              ) : (
                vehiclesList.map((v) => (
                  <tr key={v.id}>
                    <td style={{ color: 'var(--color-text-primary)', fontWeight: 600, fontFamily: 'var(--font-mono)' }}>
                      {v.vehicleNumber}
                    </td>
                    <td style={{ fontWeight: 500 }}>{v.brand}</td>
                    <td>{v.model}</td>
                    <td>{v.year ?? '—'}</td>
                    <td>{v.fuelType ?? '—'}</td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>
    </Modal>
  )
}

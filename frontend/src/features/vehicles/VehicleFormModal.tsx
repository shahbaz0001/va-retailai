import { useEffect } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { http } from '../../api/http'
import { Modal } from '../../components/Modal'
import { type CustomerDto } from '../customers/CustomerFormModal'

export type VehicleDto = {
  id: string
  customerId: string
  vehicleNumber: string
  brand: string
  model: string
  fuelType?: string | null
  year?: number | null
  chassisNumber?: string | null
  engineNumber?: string | null
  customerName: string
  customerMobileNumber: string
}

const vehicleSchema = z.object({
  customerId: z.string().min(1, 'Customer is required'),
  vehicleNumber: z.string().min(1, 'Vehicle number is required'),
  brand: z.string().min(1, 'Brand is required'),
  model: z.string().min(1, 'Model is required'),
  fuelType: z.string().nullable().or(z.literal('')),
  year: z.number().nullable().or(z.nan()),
  chassisNumber: z.string().nullable().or(z.literal('')),
  engineNumber: z.string().nullable().or(z.literal('')),
})

type VehicleFormValues = z.infer<typeof vehicleSchema>

interface Props {
  isOpen: boolean
  onClose: () => void
  vehicle?: VehicleDto | null
}

export function VehicleFormModal({ isOpen, onClose, vehicle }: Props) {
  const qc = useQueryClient()
  const isEdit = !!vehicle

  // Load customers for the dropdown
  const { data: customersData } = useQuery({
    queryKey: ['customers', 'all'],
    queryFn: async () => {
      const res = await http.get<{ items: CustomerDto[] }>('/customers', { params: { page: 1, pageSize: 1000 } })
      return res.data.items
    },
    enabled: isOpen
  })

  const { register, handleSubmit, reset, formState: { errors } } = useForm<VehicleFormValues>({
    resolver: zodResolver(vehicleSchema),
    defaultValues: {
       customerId: '',
       vehicleNumber: '',
       brand: '',
       model: '',
       fuelType: '',
       year: null,
       chassisNumber: '',
       engineNumber: ''
    }
  })

  useEffect(() => {
    if (isOpen && vehicle) {
      reset({
        customerId: vehicle.customerId,
        vehicleNumber: vehicle.vehicleNumber,
        brand: vehicle.brand,
        model: vehicle.model,
        fuelType: vehicle.fuelType ?? '',
        year: vehicle.year ?? null,
        chassisNumber: vehicle.chassisNumber ?? '',
        engineNumber: vehicle.engineNumber ?? '',
      })
    } else if (isOpen) {
      reset({
        customerId: '',
        vehicleNumber: '',
        brand: '',
        model: '',
        fuelType: '',
        year: null,
        chassisNumber: '',
        engineNumber: ''
      })
    }
  }, [isOpen, vehicle, reset])

  const saveMutation = useMutation({
    mutationFn: async (data: VehicleFormValues) => {
      const payload = { ...data, year: data.year ? Number(data.year) : null }
      if (isEdit) {
        return http.put(`/vehicles/${vehicle.id}`, payload)
      } else {
        return http.post('/vehicles', payload)
      }
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['vehicles'] })
      onClose()
    }
  })

  const onSubmit = (data: VehicleFormValues) => {
    saveMutation.mutate(data)
  }

  return (
    <Modal
      title={isEdit ? 'Edit Vehicle' : 'Add Vehicle'}
      isOpen={isOpen}
      onClose={onClose}
      maxWidth="600px"
      footer={
        <>
          <button type="button" className="btn btn-secondary" onClick={onClose} disabled={saveMutation.isPending}>
            Cancel
          </button>
          <button type="button" className="btn btn-primary" onClick={handleSubmit(onSubmit)} disabled={saveMutation.isPending}>
            {saveMutation.isPending ? 'Saving...' : 'Save'}
          </button>
        </>
      }
    >
      <form id="vehicle-form" className="input-group" onSubmit={handleSubmit(onSubmit)}>
        
        <div style={{ marginBottom: 'var(--space-3)' }}>
          <label className="input-label">Customer</label>
          <select className="input" {...register('customerId')} disabled={isEdit}>
            <option value="">-- Select Customer --</option>
            {customersData?.map(c => (
              <option key={c.id} value={c.id}>{c.name} ({c.mobileNumber})</option>
            ))}
          </select>
          {errors.customerId && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.customerId.message}</span>}
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 'var(--space-3)' }}>
          <div>
            <label className="input-label">Vehicle Number</label>
            <input className="input" {...register('vehicleNumber')} placeholder="e.g. MH12AB1234" />
            {errors.vehicleNumber && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.vehicleNumber.message}</span>}
          </div>
          <div>
            <label className="input-label">Year</label>
            <input className="input" type="number" {...register('year', { valueAsNumber: true })} placeholder="e.g. 2021" />
            {errors.year && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.year.message}</span>}
          </div>
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 'var(--space-3)', marginTop: 'var(--space-3)' }}>
          <div>
            <label className="input-label">Brand</label>
            <input className="input" {...register('brand')} placeholder="e.g. Hyundai" />
            {errors.brand && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.brand.message}</span>}
          </div>
          <div>
            <label className="input-label">Model</label>
            <input className="input" {...register('model')} placeholder="e.g. i20" />
            {errors.model && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.model.message}</span>}
          </div>
        </div>

        <div style={{ marginTop: 'var(--space-3)' }}>
          <label className="input-label">Fuel Type</label>
          <select className="input" {...register('fuelType')}>
            <option value="">-- Let empty or select --</option>
            <option value="Petrol">Petrol</option>
            <option value="Diesel">Diesel</option>
            <option value="EV">EV</option>
            <option value="Hybrid">Hybrid</option>
            <option value="CNG">CNG</option>
          </select>
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 'var(--space-3)', marginTop: 'var(--space-3)' }}>
          <div>
            <label className="input-label">Chassis Number</label>
            <input className="input" {...register('chassisNumber')} placeholder="Optional" />
          </div>
          <div>
            <label className="input-label">Engine Number</label>
            <input className="input" {...register('engineNumber')} placeholder="Optional" />
          </div>
        </div>

      </form>
    </Modal>
  )
}

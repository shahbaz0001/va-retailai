import { useEffect } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { http } from '../../api/http'
import { Modal } from '../../components/Modal'
import { type VehicleDto } from '../vehicles/VehicleFormModal'

export type BookingDto = {
  id: string
  vehicleId: string
  vehicleNumber: string
  bookingDate: string
  serviceType: number
  status: number
  notes?: string | null
}

const bookingSchema = z.object({
  vehicleId: z.string().min(1, 'Vehicle is required'),
  bookingDate: z.string().min(1, 'Booking date is required'),
  serviceType: z.number().min(1, 'Service type is required'),
  status: z.number().min(1, 'Status is required'),
  notes: z.string().nullable().or(z.literal('')),
})

type BookingFormValues = z.infer<typeof bookingSchema>

interface Props {
  isOpen: boolean
  onClose: () => void
  booking?: BookingDto | null
}

export function BookingFormModal({ isOpen, onClose, booking }: Props) {
  const qc = useQueryClient()
  const isEdit = !!booking

  // Load vehicles for the dropdown
  const { data: vehiclesData } = useQuery({
    queryKey: ['vehicles', 'all'],
    queryFn: async () => {
      const res = await http.get<{ items: VehicleDto[] }>('/vehicles', { params: { page: 1, pageSize: 1000 } })
      return res.data.items
    },
    enabled: isOpen
  })

  // Set default values including today's date formatted for datetime-local
  const todayLocal = new Date()
  todayLocal.setMinutes(todayLocal.getMinutes() - todayLocal.getTimezoneOffset())
  const defaultDateStr = todayLocal.toISOString().slice(0, 16)

  const { register, handleSubmit, reset, formState: { errors } } = useForm<BookingFormValues>({
    resolver: zodResolver(bookingSchema),
    defaultValues: {
      vehicleId: '',
      bookingDate: defaultDateStr,
      serviceType: 1,
      status: 1,
      notes: ''
    }
  })

  useEffect(() => {
    if (isOpen && booking) {
      reset({
        vehicleId: booking.vehicleId,
        bookingDate: new Date(booking.bookingDate).toISOString().slice(0, 16),
        serviceType: booking.serviceType,
        status: booking.status,
        notes: booking.notes ?? '',
      })
    } else if (isOpen) {
      reset({
        vehicleId: '',
        bookingDate: defaultDateStr,
        serviceType: 1,
        status: 1,
        notes: ''
      })
    }
  }, [isOpen, booking, reset, defaultDateStr])

  const saveMutation = useMutation({
    mutationFn: async (data: BookingFormValues) => {
      const payload = {
        ...data,
        bookingDate: new Date(data.bookingDate).toISOString()
      }
      if (isEdit) {
        return http.put(`/bookings/${booking.id}`, payload)
      } else {
        return http.post('/bookings', payload)
      }
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['bookings'] })
      onClose()
    }
  })

  const onSubmit = (data: BookingFormValues) => {
    saveMutation.mutate(data)
  }

  return (
    <Modal
      title={isEdit ? 'Edit Booking' : 'Add Booking'}
      isOpen={isOpen}
      onClose={onClose}
      maxWidth="500px"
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
      <form id="booking-form" className="input-group" onSubmit={handleSubmit(onSubmit)}>
        
        <div style={{ marginBottom: 'var(--space-3)' }}>
          <label className="input-label">Vehicle</label>
          <select className="input" {...register('vehicleId')} disabled={isEdit}>
            <option value="">-- Select Vehicle --</option>
            {vehiclesData?.map(v => (
              <option key={v.id} value={v.id}>{v.vehicleNumber} ({v.brand} {v.model})</option>
            ))}
          </select>
          {errors.vehicleId && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.vehicleId.message}</span>}
        </div>

        <div style={{ marginBottom: 'var(--space-3)' }}>
          <label className="input-label">Booking Date & Time</label>
          <input className="input" type="datetime-local" {...register('bookingDate')} />
          {errors.bookingDate && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.bookingDate.message}</span>}
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 'var(--space-3)', marginBottom: 'var(--space-3)' }}>
          <div>
            <label className="input-label">Service Type</label>
            <select className="input" {...register('serviceType', { valueAsNumber: true })}>
              <option value={1}>Routine Maintenance</option>
              <option value={2}>Repair</option>
              <option value={3}>Inspection</option>
              <option value={4}>Wash / Cleaning</option>
              <option value={5}>Bodywork</option>
              <option value={6}>Electrical</option>
              <option value={7}>Other</option>
            </select>
          </div>
          <div>
            <label className="input-label">Status</label>
            <select className="input" {...register('status', { valueAsNumber: true })}>
              <option value={1}>Pending</option>
              <option value={2}>In Progress</option>
              <option value={3}>Completed</option>
              <option value={4}>Cancelled</option>
            </select>
          </div>
        </div>

        <div>
          <label className="input-label">Notes</label>
          <textarea className="input" {...register('notes')} style={{ height: '80px', padding: 'var(--space-2) var(--space-3)', resize: 'vertical' }} placeholder="Additional notes..." />
        </div>

      </form>
    </Modal>
  )
}

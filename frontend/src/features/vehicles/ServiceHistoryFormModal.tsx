import { useEffect } from 'react'
import { useForm, useFieldArray } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { http } from '../../api/http'
import { Modal } from '../../components/Modal'
import { Plus, Trash2 } from 'lucide-react'

const partItemSchema = z.object({
  partName: z.string().min(1, 'Part name is required'),
  quantity: z.number().min(0.01, 'Quantity must be > 0'),
  unitPrice: z.number().min(0, 'Unit price must be >= 0'),
})

const serviceHistorySchema = z.object({
  vehicleId: z.string().min(1, 'Vehicle ID is required'),
  serviceDate: z.string().min(1, 'Service date is required'),
  odometerKm: z.number().nullable().or(z.nan()),
  serviceType: z.number().min(1, 'Service type is required'),
  workDescription: z.string().nullable().or(z.literal('')),
  laborCost: z.number().min(0, 'Labor cost must be >= 0'),
  nextServiceDate: z.string().nullable().or(z.literal('')),
  nextServiceKm: z.number().nullable().or(z.nan()),
  technicianName: z.string().nullable().or(z.literal('')),
  partsUsed: z.array(partItemSchema)
})

type ServiceHistoryFormValues = z.infer<typeof serviceHistorySchema>

interface Props {
  isOpen: boolean
  onClose: () => void
  vehicleId: string
  vehicleNumber: string
}

export function ServiceHistoryFormModal({ isOpen, onClose, vehicleId, vehicleNumber }: Props) {
  const qc = useQueryClient()

  const todayLocal = new Date()
  todayLocal.setMinutes(todayLocal.getMinutes() - todayLocal.getTimezoneOffset())
  const defaultDateStr = todayLocal.toISOString().slice(0, 16)

  const { register, control, handleSubmit, reset, formState: { errors } } = useForm<ServiceHistoryFormValues>({
    resolver: zodResolver(serviceHistorySchema),
    defaultValues: {
      vehicleId,
      serviceDate: defaultDateStr,
      serviceType: 1,
      odometerKm: null,
      workDescription: '',
      laborCost: 0,
      nextServiceDate: '',
      nextServiceKm: null,
      technicianName: '',
      partsUsed: []
    }
  })

  const { fields, append, remove } = useFieldArray({
    control,
    name: 'partsUsed'
  })

  useEffect(() => {
    if (isOpen) {
      reset({
        vehicleId,
        serviceDate: defaultDateStr,
        serviceType: 1,
        odometerKm: null,
        workDescription: '',
        laborCost: 0,
        nextServiceDate: '',
        nextServiceKm: null,
        technicianName: '',
        partsUsed: []
      })
    }
  }, [isOpen, vehicleId, defaultDateStr, reset])

  const saveMutation = useMutation({
    mutationFn: async (data: ServiceHistoryFormValues) => {
      const payload = {
        ...data,
        serviceDate: new Date(data.serviceDate).toISOString(),
        nextServiceDate: data.nextServiceDate ? new Date(data.nextServiceDate).toISOString() : null,
        odometerKm: data.odometerKm ? Number(data.odometerKm) : null,
        nextServiceKm: data.nextServiceKm ? Number(data.nextServiceKm) : null,
        laborCost: Number(data.laborCost)
      }
      return http.post('/services', payload)
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['service-history', vehicleNumber] })
      onClose()
    }
  })

  const onSubmit = (data: ServiceHistoryFormValues) => {
    saveMutation.mutate(data)
  }

  return (
    <Modal
      title={`Add Service Record (${vehicleNumber})`}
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
      <form id="service-history-form" className="input-group" onSubmit={handleSubmit(onSubmit)}>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 'var(--space-3)' }}>
          <div>
            <label className="input-label">Service Date & Time</label>
            <input className="input" type="datetime-local" {...register('serviceDate')} />
            {errors.serviceDate && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.serviceDate.message}</span>}
          </div>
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
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 'var(--space-3)', marginTop: 'var(--space-3)' }}>
          <div>
            <label className="input-label">Odometer (Km)</label>
            <input className="input" type="number" {...register('odometerKm', { valueAsNumber: true })} placeholder="Optional" />
          </div>
          <div>
            <label className="input-label">Technician</label>
            <input className="input" {...register('technicianName')} placeholder="Optional" />
          </div>
        </div>

        <div style={{ marginTop: 'var(--space-3)' }}>
          <label className="input-label">Work Description</label>
          <textarea className="input" {...register('workDescription')} style={{ height: '60px', padding: 'var(--space-2) var(--space-3)', resize: 'vertical' }} placeholder="Details of work performed..." />
        </div>

        <div style={{ marginTop: 'var(--space-3)' }}>
          <label className="input-label" style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <span>Parts Used</span>
            <button
              type="button"
              className="btn btn-sm btn-secondary"
              onClick={() => append({ partName: '', quantity: 1, unitPrice: 0 })}
            >
              <Plus size={14} /> Add Part
            </button>
          </label>

          <div style={{ display: 'flex', flexDirection: 'column', gap: 'var(--space-2)', marginTop: 'var(--space-2)' }}>
            {fields.map((field, index) => (
              <div key={field.id} style={{ display: 'flex', gap: 'var(--space-2)', alignItems: 'flex-start' }}>
                <div style={{ flex: 2 }}>
                  <input className="input input-sm" {...register(`partsUsed.${index}.partName`)} placeholder="Part Name" />
                  {errors.partsUsed?.[index]?.partName && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.partsUsed[index].partName.message}</span>}
                </div>
                <div style={{ flex: 1 }}>
                  <input className="input input-sm" type="number" step="0.01" {...register(`partsUsed.${index}.quantity`, { valueAsNumber: true })} placeholder="Qty" />
                </div>
                <div style={{ flex: 1 }}>
                  <input className="input input-sm" type="number" step="0.01" {...register(`partsUsed.${index}.unitPrice`, { valueAsNumber: true })} placeholder="Price/Unit" />
                </div>
                <button type="button" className="btn btn-sm btn-danger" onClick={() => remove(index)} style={{ padding: '0 var(--space-2)', height: '36px' }}>
                  <Trash2 size={16} />
                </button>
              </div>
            ))}
          </div>
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 'var(--space-3)', marginTop: 'var(--space-4)' }}>
          <div>
            <label className="input-label">Labor Cost (₹)</label>
            <input className="input" type="number" step="0.01" {...register('laborCost', { valueAsNumber: true })} />
            {errors.laborCost && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.laborCost.message}</span>}
          </div>
        </div>

        <div style={{ borderTop: '1px solid var(--gray-200)', marginTop: 'var(--space-4)', paddingTop: 'var(--space-3)' }}>
          <h4 style={{ fontSize: 'var(--text-sm)', color: 'var(--gray-700)', marginBottom: 'var(--space-2)' }}>Future Follow-up</h4>
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 'var(--space-3)' }}>
            <div>
              <label className="input-label">Next Service Date</label>
              <input className="input" type="datetime-local" {...register('nextServiceDate')} />
            </div>
            <div>
              <label className="input-label">Next Service Odo (Km)</label>
              <input className="input" type="number" {...register('nextServiceKm', { valueAsNumber: true })} />
            </div>
          </div>
        </div>

      </form>
    </Modal>
  )
}

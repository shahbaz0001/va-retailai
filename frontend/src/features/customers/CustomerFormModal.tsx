import { useEffect } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { http } from '../../api/http'
import { Modal } from '../../components/Modal'

export type CustomerDto = {
  id: string
  name: string
  mobileNumber: string
  email?: string | null
  address?: string | null
  createdAt: string
}

const customerSchema = z.object({
  name: z.string().min(1, 'Name is required'),
  mobileNumber: z.string().min(1, 'Mobile number is required'),
  email: z.string().email('Invalid email').nullable().or(z.literal('')),
  address: z.string().nullable().or(z.literal('')),
})

type CustomerFormValues = z.infer<typeof customerSchema>

interface Props {
  isOpen: boolean
  onClose: () => void
  customer?: CustomerDto | null
}

export function CustomerFormModal({ isOpen, onClose, customer }: Props) {
  const qc = useQueryClient()
  const isEdit = !!customer

  const { register, handleSubmit, reset, formState: { errors } } = useForm<CustomerFormValues>({
    resolver: zodResolver(customerSchema),
    defaultValues: {
      name: '',
      mobileNumber: '',
      email: '',
      address: '',
    }
  })

  useEffect(() => {
    if (isOpen && customer) {
      reset({
        name: customer.name,
        mobileNumber: customer.mobileNumber,
        email: customer.email ?? '',
        address: customer.address ?? '',
      })
    } else if (isOpen) {
      reset({
        name: '',
        mobileNumber: '',
        email: '',
        address: '',
      })
    }
  }, [isOpen, customer, reset])

  const saveMutation = useMutation({
    mutationFn: async (data: CustomerFormValues) => {
      const payload = {
        name: data.name,
        mobileNumber: data.mobileNumber,
        email: data.email || null,
        address: data.address || null,
      }
      if (isEdit) {
        return http.put(`/customers/${customer.id}`, payload)
      } else {
        return http.post('/customers', payload)
      }
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['customers'] })
      onClose()
    }
  })

  const onSubmit = (data: CustomerFormValues) => {
    saveMutation.mutate(data)
  }

  return (
    <Modal
      title={isEdit ? 'Edit Customer' : 'Add Customer'}
      isOpen={isOpen}
      onClose={onClose}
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
      <form id="customer-form" className="input-group" onSubmit={handleSubmit(onSubmit)}>
        <div>
          <label className="input-label">Name</label>
          <input className="input" {...register('name')} placeholder="e.g. John Doe" />
          {errors.name && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.name.message}</span>}
        </div>
        
        <div style={{ marginTop: 'var(--space-3)' }}>
          <label className="input-label">Mobile Number</label>
          <input className="input" {...register('mobileNumber')} placeholder="e.g. 9876543210" />
          {errors.mobileNumber && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.mobileNumber.message}</span>}
        </div>

        <div style={{ marginTop: 'var(--space-3)' }}>
          <label className="input-label">Email</label>
          <input className="input" type="email" {...register('email')} placeholder="e.g. john@example.com" />
          {errors.email && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.email.message}</span>}
        </div>

        <div style={{ marginTop: 'var(--space-3)' }}>
          <label className="input-label">Address</label>
          <textarea className="input" {...register('address')} style={{ height: '80px', padding: 'var(--space-2) var(--space-3)', resize: 'vertical' }} placeholder="Enter address..." />
          {errors.address && <span style={{ color: 'var(--error-600)', fontSize: 'var(--text-xs)' }}>{errors.address.message}</span>}
        </div>
      </form>
    </Modal>
  )
}

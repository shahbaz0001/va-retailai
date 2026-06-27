import { useQuery } from '@tanstack/react-query'
import { http } from '../../api/http'
import { AppShell } from '../../components/AppShell'
import { Car, DollarSign, Clock, CalendarCheck } from 'lucide-react'

type DashboardSummary = {
  kpis: {
    totalVehiclesServiced: number
    revenueToday: number
    revenueThisMonth: number
    revenueThisYear: number
    pendingServices: number
    upcomingServices: number
  }
}

const kpiConfig = [
  { key: 'totalVehiclesServiced' as const, title: 'Total Serviced', icon: <Car />, color: 'stat-icon-indigo' },
  { key: 'revenueToday' as const, title: 'Revenue Today', icon: <DollarSign />, color: 'stat-icon-emerald' },
  { key: 'pendingServices' as const, title: 'Pending Services', icon: <Clock />, color: 'stat-icon-amber' },
  { key: 'upcomingServices' as const, title: 'Upcoming', icon: <CalendarCheck />, color: 'stat-icon-blue' },
]

export function DashboardPage() {
  const { data, isLoading, error } = useQuery({
    queryKey: ['dashboardSummary'],
    queryFn: async () => {
      const res = await http.get<DashboardSummary>('/services/dashboard-summary')
      return res.data
    },
  })

  const k = data?.kpis

  return (
    <AppShell pageTitle="Dashboard">
      <div className="page-header">
        <div className="page-header-left">
          <h2 className="page-title">Dashboard</h2>
          <p className="page-subtitle">Overview of your service operations</p>
        </div>
      </div>

      {error ? (
        <div className="error-banner">
          <span>⚠</span> Failed to load dashboard data. Please check your connection.
        </div>
      ) : null}

      <div className="stats-grid stagger">
        {kpiConfig.map((kpi) => (
          <div key={kpi.key} className="stat-card">
            <div className={`stat-icon ${kpi.color}`}>
              {kpi.icon}
            </div>
            <div className="stat-content">
              <div className="stat-label">{kpi.title}</div>
              <div className="stat-value">
                {isLoading ? (
                  <span className="shimmer shimmer-text" />
                ) : (
                  String(k?.[kpi.key] ?? 0)
                )}
              </div>
            </div>
          </div>
        ))}
      </div>
    </AppShell>
  )
}

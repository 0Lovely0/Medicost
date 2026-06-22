import React, { useState, useEffect } from 'react';
import { 
  Users, Stethoscope, Package, FileText, Target, Clipboard, 
  Bell, Plus, ChevronRight, Activity, TrendingUp 
} from 'lucide-react';
import { 
  BarChart, Bar, AreaChart, Area, XAxis, YAxis, 
  Tooltip, ResponsiveContainer, CartesianGrid 
} from 'recharts';

// --- Types ---
interface DashboardData {
  totalClients: number; totalServices: number; totalPackages: number;
  totalInquiries: number; totalLeads: number; totalEstimates: number;
  todayInquiries: number; todayLeads: number; todayEstimates: number;
  monthlyInquiries: number; monthlyLeads: number; monthlyEstimates: number;
}

// --- Components ---
const Skeleton = ({ className }: { className: string }) => (
  <div className={`animate-pulse bg-slate-200 rounded-xl ${className}`} />
);

const KPICard = ({ title, value, icon: Icon }: any) => (
  <div className="bg-white p-6 rounded-[20px] shadow-sm border border-slate-100 hover:shadow-md transition-all duration-300 group">
    <div className="flex items-center gap-4">
      <div className="p-3 bg-brand-navy/10 rounded-xl text-brand-navy group-hover:bg-brand-navy group-hover:text-white transition-colors">
        <Icon size={24} />
      </div>
      <div>
        <p className="text-sm text-slate-500">{title}</p>
        <h3 className="text-2xl font-bold text-slate-900">{value}</h3>
      </div>
    </div>
  </div>
);

export default function Dashboard() {
  const [data, setData] = useState<DashboardData | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Simulated API call
    setTimeout(() => {
      setData({
        totalClients: 3, totalServices: 5, totalPackages: 4,
        totalInquiries: 3, totalLeads: 5, totalEstimates: 4,
        todayInquiries: 0, todayLeads: 0, todayEstimates: 0,
        monthlyInquiries: 2, monthlyLeads: 5, monthlyEstimates: 4
      });
      setLoading(false);
    }, 1500);
  }, []);

  if (loading) return <div className="p-8 space-y-8"><Skeleton className="h-20 w-full" /><Skeleton className="h-64 w-full" /></div>;

  return (
    <div className="min-h-screen bg-[#fffdf9] p-1">
      {/* Header */}
      <header className="flex justify-between items-end mb-8">
        <div>
          <h1 className="text-3xl font-bold text-[#00314a]">Dashboard</h1>
          <p className="text-[#64748b]">Welcome back, Admin. Here is your practice overview.</p>
        </div>
        <div className="flex items-center gap-4">
          <button className="p-2 bg-white rounded-full border border-slate-200"><Bell size={20} /></button>
          <div className="w-10 h-10 bg-[#00314a] rounded-full flex items-center justify-center text-white font-bold">JD</div>
        </div>
      </header>

      {/* KPI Grid */}
      <div className="grid grid-cols-6 gap-6 mb-8">
        {[
          { t: 'Clients', v: data?.totalClients, i: Users },
          { t: 'Services', v: data?.totalServices, i: Stethoscope },
          { t: 'Packages', v: data?.totalPackages, i: Package },
          { t: 'Inquiries', v: data?.totalInquiries, i: FileText },
          { t: 'Leads', v: data?.totalLeads, i: Target },
          { t: 'Estimates', v: data?.totalEstimates, i: Clipboard },
        ].map((item, idx) => <KPICard key={idx} title={item.t} value={item.v} icon={item.i} />)}
      </div>

      {/* Analytics Section */}
      <div className="grid grid-cols-3 gap-8">
        <div className="col-span-2 bg-white p-6 rounded-[20px] shadow-sm border border-slate-100">
          <h2 className="font-bold text-[#00314a] mb-6">Business Analytics Overview</h2>
          <div className="h-[300px]">
            <ResponsiveContainer width="100%" height="100%">
              <AreaChart data={[{ name: 'Month', Inquiries: data?.monthlyInquiries, Leads: data?.monthlyLeads, Estimates: data?.monthlyEstimates }]}>
                <defs><linearGradient id="colorNavy" x1="0" y1="0" x2="0" y2="1"><stop offset="5%" stopColor="#00314a" stopOpacity={0.8}/></linearGradient></defs>
                <CartesianGrid strokeDasharray="3 3" vertical={false} />
                <XAxis dataKey="name" />
                <Tooltip />
                <Area type="monotone" dataKey="Leads" stroke="#00314a" fill="url(#colorNavy)" />
              </AreaChart>
            </ResponsiveContainer>
          </div>
        </div>

        {/* Quick Actions */}
        <div className="bg-[#00314a] p-6 rounded-[20px] text-white">
          <h2 className="font-bold mb-6">Quick Actions</h2>
          <div className="space-y-3">
            {['Add Client', 'Add Service', 'Add Package', 'Create Inquiry', 'Create Lead'].map(act => (
              <button key={act} className="w-full flex justify-between items-center p-3 hover:bg-white/10 rounded-xl transition-all">
                {act} <ChevronRight size={18} />
              </button>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}
import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuthStore } from '../stores/authStore';
import { taskService, instanceService } from '../services/api';

export const DashboardPage: React.FC = () => {
  const navigate = useNavigate();
  const { user } = useAuthStore();
  const [stats, setStats] = useState({ pendingTasks: 0, runningInstances: 0, completedTasks: 0 });
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const load = async () => {
      try {
        const [tasksRes, instancesRes] = await Promise.allSettled([
          taskService.getMyTasks(),
          instanceService.list(),
        ]);

        const tasks = tasksRes.status === 'fulfilled' ? (tasksRes.value.data.items || tasksRes.value.data || []) : [];
        const instances = instancesRes.status === 'fulfilled' ? (instancesRes.value.data.items || instancesRes.value.data || []) : [];

        setStats({
          pendingTasks: tasks.filter((t: { status: string }) => t.status === 'Pending').length,
          runningInstances: instances.filter((i: { status: string }) => i.status === 'Running').length,
          completedTasks: tasks.filter((t: { status: string }) => t.status === 'Completed').length,
        });
      } catch {
        // Dashboard stats are best-effort
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  if (loading) return <div style={styles.container}>Loading dashboard...</div>;

  return (
    <div style={styles.container}>
      <h1>Dashboard</h1>
      <p style={styles.welcome}>Welcome back, {user?.email}!</p>

      <div style={styles.statsGrid}>
        <div style={styles.card} onClick={() => navigate('/tasks')} role="button" tabIndex={0}>
          <p style={{ ...styles.cardValue, color: '#ff9800' }}>{stats.pendingTasks}</p>
          <p style={styles.cardTitle}>Pending Tasks</p>
        </div>
        <div style={styles.card} onClick={() => navigate('/instances')} role="button" tabIndex={0}>
          <p style={{ ...styles.cardValue, color: '#2196f3' }}>{stats.runningInstances}</p>
          <p style={styles.cardTitle}>Running Instances</p>
        </div>
        <div style={styles.card}>
          <p style={{ ...styles.cardValue, color: '#4caf50' }}>{stats.completedTasks}</p>
          <p style={styles.cardTitle}>Completed Tasks</p>
        </div>
      </div>

      <div style={styles.quickActions}>
        <h2>Quick Actions</h2>
        <div style={styles.actionsGrid}>
          <button onClick={() => navigate('/tasks')} style={styles.actionBtn}>
            View My Tasks
          </button>
          <button onClick={() => navigate('/workflows')} style={styles.actionBtn}>
            Manage Workflows
          </button>
          <button onClick={() => navigate('/instances')} style={styles.actionBtn}>
            View Instances
          </button>
        </div>
      </div>
    </div>
  );
};

const styles: Record<string, React.CSSProperties> = {
  container: { padding: '20px', maxWidth: '1000px', margin: '0 auto' },
  welcome: { color: '#666', marginBottom: '24px' },
  statsGrid: { display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: '16px', marginBottom: '32px' },
  card: {
    backgroundColor: 'white', padding: '24px', borderRadius: '8px',
    boxShadow: '0 1px 3px rgba(0,0,0,0.1)', cursor: 'pointer',
    textAlign: 'center', transition: 'box-shadow 0.15s',
  },
  cardValue: { fontSize: '36px', fontWeight: 'bold', margin: 0 },
  cardTitle: { fontSize: '14px', color: '#666', margin: '8px 0 0' },
  quickActions: { marginTop: '16px' },
  actionsGrid: { display: 'flex', gap: '12px', marginTop: '12px' },
  actionBtn: {
    padding: '12px 24px', backgroundColor: '#1976d2', color: 'white',
    border: 'none', borderRadius: '6px', cursor: 'pointer', fontSize: '14px', fontWeight: 500,
  },
};

import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { instanceService } from '../services/api';
import type { WorkflowInstance } from '../types';

export const InstanceListPage: React.FC = () => {
  const navigate = useNavigate();
  const [instances, setInstances] = useState<WorkflowInstance[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const load = async () => {
      try {
        const response = await instanceService.list();
        setInstances(response.data.items || response.data || []);
      } catch (err) {
        console.error('Failed to load instances:', err);
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  const handleCancel = async (id: string) => {
    try {
      await instanceService.cancel(id);
      setInstances((prev) =>
        prev.map((inst) =>
          inst.id === id ? { ...inst, status: 'Cancelled' as const } : inst
        )
      );
    } catch (err) {
      console.error('Failed to cancel instance:', err);
    }
  };

  if (loading) return <div style={styles.container}>Loading instances...</div>;

  const statusColor = (status: string) => {
    switch (status) {
      case 'Running': return '#2196f3';
      case 'Completed': return '#4caf50';
      case 'Failed': return '#f44336';
      case 'Cancelled': return '#9e9e9e';
      default: return '#ff9800';
    }
  };

  return (
    <div style={styles.container}>
      <h1>Workflow Instances</h1>

      {instances.length === 0 ? (
        <p style={styles.empty}>No workflow instances yet.</p>
      ) : (
        <table style={styles.table}>
          <thead>
            <tr>
              <th style={styles.th}>Workflow</th>
              <th style={styles.th}>Status</th>
              <th style={styles.th}>Current Step</th>
              <th style={styles.th}>Tasks</th>
              <th style={styles.th}>Started</th>
              <th style={styles.th}>Actions</th>
            </tr>
          </thead>
          <tbody>
            {instances.map((inst) => (
              <tr key={inst.id} style={styles.tr}>
                <td style={styles.td}>{inst.workflowName}</td>
                <td style={styles.td}>
                  <span style={{ ...styles.badge, backgroundColor: statusColor(inst.status) }}>
                    {inst.status}
                  </span>
                </td>
                <td style={styles.td}>{inst.currentStepId || '-'}</td>
                <td style={styles.td}>{inst.taskCount}</td>
                <td style={styles.td}>{new Date(inst.startedAt).toLocaleString()}</td>
                <td style={styles.td}>
                  <button
                    onClick={() => navigate(`/instances/${inst.id}`)}
                    style={styles.viewBtn}
                  >
                    View
                  </button>
                  {inst.status === 'Running' && (
                    <button
                      onClick={() => handleCancel(inst.id)}
                      style={styles.cancelBtn}
                    >
                      Cancel
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
};

const styles: Record<string, React.CSSProperties> = {
  container: { padding: '20px', maxWidth: '1200px', margin: '0 auto' },
  empty: { textAlign: 'center', color: '#999', marginTop: '60px' },
  table: { width: '100%', borderCollapse: 'collapse', marginTop: '20px', backgroundColor: 'white', borderRadius: '8px', overflow: 'hidden', boxShadow: '0 1px 3px rgba(0,0,0,0.1)' },
  th: { textAlign: 'left', padding: '12px 16px', backgroundColor: '#f5f5f5', fontSize: '13px', fontWeight: 600, color: '#555' },
  tr: { borderBottom: '1px solid #eee' },
  td: { padding: '12px 16px', fontSize: '14px' },
  badge: { padding: '3px 10px', borderRadius: '10px', color: 'white', fontSize: '11px', fontWeight: 600 },
  viewBtn: { padding: '4px 12px', backgroundColor: '#1976d2', color: 'white', border: 'none', borderRadius: '4px', cursor: 'pointer', marginRight: '8px', fontSize: '12px' },
  cancelBtn: { padding: '4px 12px', backgroundColor: '#f44336', color: 'white', border: 'none', borderRadius: '4px', cursor: 'pointer', fontSize: '12px' },
};

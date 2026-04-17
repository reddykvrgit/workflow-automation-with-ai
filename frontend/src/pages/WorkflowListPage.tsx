import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { workflowService } from '../services/api';
import type { WorkflowDefinition } from '../types';

export const WorkflowListPage: React.FC = () => {
  const navigate = useNavigate();
  const [workflows, setWorkflows] = useState<WorkflowDefinition[]>([]);
  const [loading, setLoading] = useState(true);
  const [creating, setCreating] = useState(false);
  const [newName, setNewName] = useState('');

  useEffect(() => {
    loadWorkflows();
  }, []);

  const loadWorkflows = async () => {
    try {
      const response = await workflowService.list();
      setWorkflows(response.data.items || response.data || []);
    } catch (err) {
      console.error('Failed to load workflows:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = async () => {
    if (!newName.trim()) return;
    try {
      const response = await workflowService.create({ name: newName });
      const newWorkflow = response.data;
      navigate(`/workflows/${newWorkflow.id || newWorkflow.workflowId}`);
    } catch (err) {
      console.error('Failed to create workflow:', err);
    }
  };

  if (loading) return <div style={styles.container}>Loading workflows...</div>;

  return (
    <div style={styles.container}>
      <div style={styles.header}>
        <h1>Workflows</h1>
        <div style={styles.createForm}>
          {creating ? (
            <>
              <input
                type="text"
                value={newName}
                onChange={(e) => setNewName(e.target.value)}
                placeholder="Workflow name..."
                style={styles.input}
                onKeyDown={(e) => e.key === 'Enter' && handleCreate()}
                autoFocus
              />
              <button onClick={handleCreate} style={styles.createBtn}>Create</button>
              <button onClick={() => setCreating(false)} style={styles.cancelBtn}>Cancel</button>
            </>
          ) : (
            <button onClick={() => setCreating(true)} style={styles.createBtn}>
              + New Workflow
            </button>
          )}
        </div>
      </div>

      {workflows.length === 0 ? (
        <p style={styles.empty}>No workflows yet. Create your first workflow to get started.</p>
      ) : (
        <div style={styles.grid}>
          {workflows.map((wf) => (
            <div
              key={wf.id}
              style={styles.card}
              onClick={() => navigate(`/workflows/${wf.id}`)}
              role="button"
              tabIndex={0}
            >
              <div style={styles.cardHeader}>
                <h3 style={styles.cardTitle}>{wf.name}</h3>
                <span style={{
                  ...styles.badge,
                  backgroundColor: wf.status === 'Published' ? '#4caf50' :
                    wf.status === 'Draft' ? '#ff9800' : '#9e9e9e',
                }}>
                  {wf.status}
                </span>
              </div>
              <p style={styles.cardDesc}>{wf.description || 'No description'}</p>
              <p style={styles.cardMeta}>
                v{wf.version} &middot; Updated {new Date(wf.updatedAt).toLocaleDateString()}
              </p>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

const styles: Record<string, React.CSSProperties> = {
  container: { padding: '20px', maxWidth: '1200px', margin: '0 auto' },
  header: { display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '24px' },
  createForm: { display: 'flex', gap: '8px', alignItems: 'center' },
  input: { padding: '8px 12px', border: '1px solid #ddd', borderRadius: '4px', fontSize: '14px' },
  createBtn: {
    padding: '8px 16px', backgroundColor: '#1976d2', color: 'white',
    border: 'none', borderRadius: '4px', cursor: 'pointer', fontWeight: 600,
  },
  cancelBtn: {
    padding: '8px 16px', backgroundColor: '#eee', color: '#333',
    border: 'none', borderRadius: '4px', cursor: 'pointer',
  },
  empty: { textAlign: 'center', color: '#999', marginTop: '60px', fontSize: '16px' },
  grid: { display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: '16px' },
  card: {
    backgroundColor: 'white', padding: '20px', borderRadius: '8px',
    boxShadow: '0 1px 3px rgba(0,0,0,0.1)', cursor: 'pointer',
    transition: 'box-shadow 0.15s',
  },
  cardHeader: { display: 'flex', justifyContent: 'space-between', alignItems: 'center' },
  cardTitle: { margin: 0, fontSize: '16px' },
  badge: { padding: '2px 8px', borderRadius: '10px', color: 'white', fontSize: '11px', fontWeight: 600 },
  cardDesc: { color: '#666', fontSize: '13px', margin: '8px 0' },
  cardMeta: { color: '#999', fontSize: '12px', margin: 0 },
};

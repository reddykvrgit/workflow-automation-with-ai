import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { taskService } from '../services/api';
import { DynamicFormRenderer } from '../components/forms/DynamicFormRenderer';
import type { WorkflowTask } from '../types';

export const TaskDetailPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [task, setTask] = useState<WorkflowTask | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [completing, setCompleting] = useState(false);

  useEffect(() => {
    if (!id) return;
    const fetchTask = async () => {
      try {
        const response = await taskService.get(id);
        setTask(response.data);
      } catch (err: unknown) {
        setError(err instanceof Error ? err.message : 'Failed to load task');
      } finally {
        setLoading(false);
      }
    };
    fetchTask();
  }, [id]);

  const handleComplete = async (outcome: string) => {
    if (!id) return;
    setCompleting(true);
    try {
      await taskService.complete(id, outcome);
      navigate('/tasks');
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Failed to complete task');
    } finally {
      setCompleting(false);
    }
  };

  const handleFormSubmit = (data: Record<string, string | boolean | number>) => {
    if (!id) return;
    taskService.complete(id, 'Approved', JSON.stringify(data)).then(() => {
      navigate('/tasks');
    }).catch((err: unknown) => {
      setError(err instanceof Error ? err.message : 'Failed to complete task');
    });
  };

  if (loading) return <div style={styles.container}>Loading task...</div>;
  if (error) return <div style={styles.container}><div style={styles.error}>{error}</div></div>;
  if (!task) return <div style={styles.container}>Task not found</div>;

  // Parse form schema from task metadata if available
  const formFields = task.description ? tryParseFormFields(task.description) : null;

  return (
    <div style={styles.container}>
      <button onClick={() => navigate('/tasks')} style={styles.backBtn}>
        &larr; Back to Tasks
      </button>

      <div style={styles.card}>
        <div style={styles.header}>
          <h1 style={styles.title}>{task.name}</h1>
          <span style={{
            ...styles.badge,
            backgroundColor: task.status === 'Pending' ? '#ff9800' :
              task.status === 'Completed' ? '#4caf50' : '#2196f3',
          }}>
            {task.status}
          </span>
        </div>

        <div style={styles.meta}>
          <div><strong>Step ID:</strong> {task.stepId}</div>
          <div><strong>Type:</strong> {task.taskType}</div>
          <div><strong>Created:</strong> {new Date(task.createdAt).toLocaleString()}</div>
          {task.dueAt && (
            <div><strong>Due:</strong> {new Date(task.dueAt).toLocaleString()}</div>
          )}
          {task.completedAt && (
            <div><strong>Completed:</strong> {new Date(task.completedAt).toLocaleString()}</div>
          )}
          {task.result && (
            <div><strong>Result:</strong> {task.result}</div>
          )}
        </div>

        {task.description && !formFields && (
          <div style={styles.description}>
            <h3>Description</h3>
            <p>{task.description}</p>
          </div>
        )}
      </div>

      {task.status === 'Pending' && (
        <div style={styles.card}>
          <h2>Complete Task</h2>

          {formFields ? (
            <DynamicFormRenderer
              fields={formFields}
              onSubmit={handleFormSubmit}
              submitLabel="Submit & Approve"
              disabled={completing}
            />
          ) : (
            <div style={styles.actions}>
              <button
                onClick={() => handleComplete('Approved')}
                disabled={completing}
                style={{ ...styles.actionBtn, backgroundColor: '#4caf50' }}
              >
                {completing ? 'Processing...' : 'Approve'}
              </button>
              <button
                onClick={() => handleComplete('Rejected')}
                disabled={completing}
                style={{ ...styles.actionBtn, backgroundColor: '#f44336' }}
              >
                Reject
              </button>
            </div>
          )}
        </div>
      )}
    </div>
  );
};

function tryParseFormFields(description: string) {
  try {
    const parsed = JSON.parse(description);
    if (Array.isArray(parsed) && parsed.length > 0 && parsed[0].key) {
      return parsed;
    }
  } catch {
    // Not a JSON form schema
  }
  return null;
}

const styles: Record<string, React.CSSProperties> = {
  container: { padding: '20px', maxWidth: '800px', margin: '0 auto' },
  backBtn: {
    background: 'none',
    border: 'none',
    color: '#1976d2',
    cursor: 'pointer',
    fontSize: '14px',
    padding: '4px 0',
    marginBottom: '16px',
  },
  card: {
    backgroundColor: 'white',
    padding: '24px',
    borderRadius: '8px',
    boxShadow: '0 1px 3px rgba(0,0,0,0.1)',
    marginBottom: '16px',
  },
  header: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: '16px',
  },
  title: { margin: 0, fontSize: '24px' },
  badge: {
    padding: '4px 12px',
    borderRadius: '12px',
    color: 'white',
    fontSize: '12px',
    fontWeight: 600,
  },
  meta: {
    display: 'grid',
    gridTemplateColumns: '1fr 1fr',
    gap: '8px',
    fontSize: '14px',
    color: '#555',
  },
  description: { marginTop: '16px' },
  actions: { display: 'flex', gap: '12px', marginTop: '16px' },
  actionBtn: {
    padding: '10px 24px',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    fontWeight: 'bold',
    fontSize: '14px',
  },
  error: {
    color: '#d32f2f',
    backgroundColor: '#fdecea',
    padding: '12px',
    borderRadius: '4px',
  },
};

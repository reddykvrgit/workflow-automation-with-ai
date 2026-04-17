import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { taskService } from '../services/api';
import type { WorkflowTask } from '../types';

export const TaskInboxPage: React.FC = () => {
  const navigate = useNavigate();
  const [tasks, setTasks] = useState<WorkflowTask[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchTasks = async () => {
      try {
        const response = await taskService.getMyTasks();
        setTasks(response.data.items || response.data || []);
      } catch (err: unknown) {
        setError(err instanceof Error ? err.message : 'Failed to load tasks');
      } finally {
        setLoading(false);
      }
    };
    fetchTasks();
  }, []);

  const handleComplete = async (taskId: string) => {
    try {
      await taskService.complete(taskId, 'Approved');
      setTasks((prev) =>
        prev.map((t) =>
          t.id === taskId ? { ...t, status: 'Completed' as const } : t
        )
      );
    } catch (err) {
      console.error('Error completing task:', err);
    }
  };

  if (loading) return <div style={styles.container}>Loading tasks...</div>;
  if (error) return <div style={styles.container}><div style={styles.error}>{error}</div></div>;

  const pendingTasks = tasks.filter((t) => t.status === 'Pending');
  const completedTasks = tasks.filter((t) => t.status === 'Completed');

  return (
    <div style={styles.container}>
      <h1>My Tasks</h1>

      <h2 style={styles.sectionTitle}>
        Pending ({pendingTasks.length})
      </h2>

      {pendingTasks.length === 0 ? (
        <p style={styles.empty}>No pending tasks</p>
      ) : (
        <div style={styles.taskList}>
          {pendingTasks.map((task) => (
            <div key={task.id} style={styles.taskCard}>
              <div style={styles.taskMain}>
                <h3
                  style={styles.taskName}
                  onClick={() => navigate(`/tasks/${task.id}`)}
                  role="button"
                  tabIndex={0}
                >
                  {task.name}
                </h3>
                <p style={styles.taskMeta}>
                  {task.taskType} &middot; Step: {task.stepId}
                  {task.dueAt && (
                    <> &middot; Due: {new Date(task.dueAt).toLocaleDateString()}</>
                  )}
                </p>
              </div>
              <div style={styles.taskActions}>
                <button
                  onClick={() => navigate(`/tasks/${task.id}`)}
                  style={styles.viewBtn}
                >
                  View
                </button>
                <button
                  onClick={() => handleComplete(task.id)}
                  style={styles.completeBtn}
                >
                  Complete
                </button>
              </div>
            </div>
          ))}
        </div>
      )}

      {completedTasks.length > 0 && (
        <>
          <h2 style={styles.sectionTitle}>Completed ({completedTasks.length})</h2>
          <div style={styles.taskList}>
            {completedTasks.map((task) => (
              <div key={task.id} style={{ ...styles.taskCard, opacity: 0.6 }}>
                <div style={styles.taskMain}>
                  <h3 style={styles.taskName}>{task.name}</h3>
                  <p style={styles.taskMeta}>
                    {task.result && `Result: ${task.result}`}
                    {task.completedAt && ` \u00b7 ${new Date(task.completedAt).toLocaleString()}`}
                  </p>
                </div>
              </div>
            ))}
          </div>
        </>
      )}
    </div>
  );
};

const styles: Record<string, React.CSSProperties> = {
  container: { padding: '20px', maxWidth: '900px', margin: '0 auto' },
  sectionTitle: { fontSize: '16px', color: '#555', marginTop: '24px', marginBottom: '12px' },
  empty: { textAlign: 'center', color: '#999', padding: '40px' },
  error: { color: '#d32f2f', backgroundColor: '#fdecea', padding: '12px', borderRadius: '4px' },
  taskList: { display: 'flex', flexDirection: 'column', gap: '8px' },
  taskCard: {
    backgroundColor: 'white', padding: '16px 20px', borderRadius: '8px',
    boxShadow: '0 1px 3px rgba(0,0,0,0.08)', display: 'flex',
    justifyContent: 'space-between', alignItems: 'center',
  },
  taskMain: { flex: 1 },
  taskName: { margin: 0, fontSize: '15px', cursor: 'pointer', color: '#1976d2' },
  taskMeta: { margin: '4px 0 0', fontSize: '12px', color: '#999' },
  taskActions: { display: 'flex', gap: '8px' },
  viewBtn: { padding: '6px 12px', backgroundColor: '#e3f2fd', color: '#1976d2', border: 'none', borderRadius: '4px', cursor: 'pointer', fontSize: '12px' },
  completeBtn: { padding: '6px 12px', backgroundColor: '#4caf50', color: 'white', border: 'none', borderRadius: '4px', cursor: 'pointer', fontSize: '12px', fontWeight: 600 },
};

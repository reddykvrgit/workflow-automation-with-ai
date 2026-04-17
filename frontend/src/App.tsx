import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { useAuthStore } from './stores/authStore';
import { Sidebar } from './components/Sidebar';
import { LoginPage } from './pages/LoginPage';
import { DashboardPage } from './pages/DashboardPage';
import { TaskInboxPage } from './pages/TaskInboxPage';
import { TaskDetailPage } from './pages/TaskDetailPage';
import { WorkflowListPage } from './pages/WorkflowListPage';
import { WorkflowDesignerPage } from './pages/WorkflowDesignerPage';
import { InstanceListPage } from './pages/InstanceListPage';

const ProtectedRoute: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { isAuthenticated } = useAuthStore();
  if (!isAuthenticated) return <Navigate to="/login" replace />;
  return <>{children}</>;
};

const AppLayout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  return (
    <div style={styles.layout}>
      <Sidebar />
      <main style={styles.main}>{children}</main>
    </div>
  );
};

export const App: React.FC = () => {
  const { isAuthenticated, logout } = useAuthStore();

  return (
    <Router>
      <nav style={styles.navbar}>
        <h1 style={styles.brand}>Workflow Automation</h1>
        {isAuthenticated && (
          <button onClick={() => logout()} style={styles.logoutBtn}>
            Logout
          </button>
        )}
      </nav>

      <Routes>
        <Route path="/login" element={<LoginPage />} />

        <Route path="/" element={<ProtectedRoute><AppLayout><DashboardPage /></AppLayout></ProtectedRoute>} />
        <Route path="/tasks" element={<ProtectedRoute><AppLayout><TaskInboxPage /></AppLayout></ProtectedRoute>} />
        <Route path="/tasks/:id" element={<ProtectedRoute><AppLayout><TaskDetailPage /></AppLayout></ProtectedRoute>} />
        <Route path="/workflows" element={<ProtectedRoute><AppLayout><WorkflowListPage /></AppLayout></ProtectedRoute>} />
        <Route path="/workflows/:id" element={<ProtectedRoute><AppLayout><WorkflowDesignerPage /></AppLayout></ProtectedRoute>} />
        <Route path="/instances" element={<ProtectedRoute><AppLayout><InstanceListPage /></AppLayout></ProtectedRoute>} />

        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </Router>
  );
};

const styles: Record<string, React.CSSProperties> = {
  navbar: {
    backgroundColor: '#1a1a2e',
    color: 'white',
    padding: '0 20px',
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    height: '56px',
  },
  brand: { fontSize: '18px', fontWeight: 600, margin: 0 },
  logoutBtn: {
    backgroundColor: 'transparent',
    color: '#ccc',
    border: '1px solid #555',
    padding: '6px 14px',
    borderRadius: '4px',
    cursor: 'pointer',
    fontSize: '13px',
  },
  layout: { display: 'flex', minHeight: 'calc(100vh - 56px)' },
  main: { flex: 1, backgroundColor: '#f5f5f5', overflow: 'auto' },
};

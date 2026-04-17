import React from 'react';
import { NavLink } from 'react-router-dom';

const navItems = [
  { path: '/', label: 'Dashboard', icon: '\u25A0' },
  { path: '/tasks', label: 'My Tasks', icon: '\u2611' },
  { path: '/workflows', label: 'Workflows', icon: '\u2699' },
  { path: '/instances', label: 'Instances', icon: '\u25B6' },
];

export const Sidebar: React.FC = () => {
  return (
    <aside style={styles.sidebar}>
      <nav>
        {navItems.map((item) => (
          <NavLink
            key={item.path}
            to={item.path}
            end={item.path === '/'}
            style={({ isActive }) => ({
              ...styles.navItem,
              backgroundColor: isActive ? '#e3f2fd' : 'transparent',
              color: isActive ? '#1976d2' : '#555',
              fontWeight: isActive ? 600 : 400,
            })}
          >
            <span style={styles.icon}>{item.icon}</span>
            {item.label}
          </NavLink>
        ))}
      </nav>
    </aside>
  );
};

const styles: Record<string, React.CSSProperties> = {
  sidebar: {
    width: '220px',
    minHeight: 'calc(100vh - 60px)',
    backgroundColor: '#fafafa',
    borderRight: '1px solid #e0e0e0',
    paddingTop: '16px',
  },
  navItem: {
    display: 'flex',
    alignItems: 'center',
    gap: '10px',
    padding: '12px 20px',
    textDecoration: 'none',
    fontSize: '14px',
    borderRadius: '0 24px 24px 0',
    marginRight: '12px',
    transition: 'background-color 0.15s',
  },
  icon: { fontSize: '16px' },
};

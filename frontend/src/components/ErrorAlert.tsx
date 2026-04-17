import React from 'react';

export const ErrorAlert: React.FC<{ message: string; onDismiss?: () => void }> = ({
  message,
  onDismiss,
}) => (
  <div style={styles.container}>
    <span>{message}</span>
    {onDismiss && (
      <button onClick={onDismiss} style={styles.closeBtn}>
        ×
      </button>
    )}
  </div>
);

const styles = {
  container: {
    backgroundColor: '#f8d7da',
    color: '#721c24',
    padding: '12px 20px',
    borderRadius: '4px',
    marginBottom: '20px',
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
  },
  closeBtn: {
    background: 'none',
    border: 'none',
    fontSize: '24px',
    cursor: 'pointer',
    color: '#721c24',
  },
};

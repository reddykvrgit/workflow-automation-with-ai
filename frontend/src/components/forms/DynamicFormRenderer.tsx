import React, { useState } from 'react';

interface FormField {
  key: string;
  label: string;
  type: 'text' | 'textarea' | 'select' | 'checkbox' | 'number';
  required?: boolean;
  options?: string[];
  placeholder?: string;
}

interface DynamicFormRendererProps {
  fields: FormField[];
  onSubmit: (data: Record<string, string | boolean | number>) => void;
  submitLabel?: string;
  disabled?: boolean;
}

export const DynamicFormRenderer: React.FC<DynamicFormRendererProps> = ({
  fields,
  onSubmit,
  submitLabel = 'Submit',
  disabled = false,
}) => {
  const [formData, setFormData] = useState<Record<string, string | boolean | number>>({});

  const handleChange = (key: string, value: string | boolean | number) => {
    setFormData((prev) => ({ ...prev, [key]: value }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit(formData);
  };

  return (
    <form onSubmit={handleSubmit} style={styles.form}>
      {fields.map((field) => (
        <div key={field.key} style={styles.fieldGroup}>
          <label style={styles.label}>
            {field.label}
            {field.required && <span style={styles.required}> *</span>}
          </label>

          {field.type === 'textarea' ? (
            <textarea
              value={(formData[field.key] as string) || ''}
              onChange={(e) => handleChange(field.key, e.target.value)}
              placeholder={field.placeholder}
              required={field.required}
              disabled={disabled}
              style={{ ...styles.input, minHeight: '80px', resize: 'vertical' as const }}
            />
          ) : field.type === 'select' ? (
            <select
              value={(formData[field.key] as string) || ''}
              onChange={(e) => handleChange(field.key, e.target.value)}
              required={field.required}
              disabled={disabled}
              style={styles.input}
            >
              <option value="">Select...</option>
              {field.options?.map((opt) => (
                <option key={opt} value={opt}>{opt}</option>
              ))}
            </select>
          ) : field.type === 'checkbox' ? (
            <input
              type="checkbox"
              checked={!!formData[field.key]}
              onChange={(e) => handleChange(field.key, e.target.checked)}
              disabled={disabled}
            />
          ) : (
            <input
              type={field.type}
              value={(formData[field.key] as string) || ''}
              onChange={(e) => handleChange(field.key, field.type === 'number' ? Number(e.target.value) : e.target.value)}
              placeholder={field.placeholder}
              required={field.required}
              disabled={disabled}
              style={styles.input}
            />
          )}
        </div>
      ))}

      <button type="submit" disabled={disabled} style={styles.submitBtn}>
        {submitLabel}
      </button>
    </form>
  );
};

const styles: Record<string, React.CSSProperties> = {
  form: { display: 'flex', flexDirection: 'column', gap: '16px' },
  fieldGroup: { display: 'flex', flexDirection: 'column', gap: '4px' },
  label: { fontWeight: 600, fontSize: '14px', color: '#333' },
  required: { color: '#dc3545' },
  input: {
    padding: '8px 12px',
    border: '1px solid #ddd',
    borderRadius: '4px',
    fontSize: '14px',
    width: '100%',
    boxSizing: 'border-box',
  },
  submitBtn: {
    padding: '10px 20px',
    backgroundColor: '#28a745',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    fontWeight: 'bold',
    fontSize: '14px',
    marginTop: '8px',
  },
};

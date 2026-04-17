import axios, { AxiosInstance } from 'axios';

const API_BASE_URL = import.meta.env.VITE_API_URL || '';

// In-memory token storage (never localStorage for access tokens)
let accessToken: string | null = null;

export const setAccessToken = (token: string | null) => {
  accessToken = token;
};

export const getAccessToken = () => accessToken;

export const apiClient: AxiosInstance = axios.create({
  baseURL: API_BASE_URL,
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add JWT token to outgoing requests
apiClient.interceptors.request.use(
  (config) => {
    if (accessToken) {
      config.headers.Authorization = `Bearer ${accessToken}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Handle token refresh on 401
apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;

    if (error.response?.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;

      try {
        const response = await apiClient.post('/v1/auth/refresh');
        const newToken = response.data.accessToken;
        setAccessToken(newToken);
        originalRequest.headers.Authorization = `Bearer ${newToken}`;
        return apiClient(originalRequest);
      } catch {
        setAccessToken(null);
        window.location.href = '/login';
        return Promise.reject(error);
      }
    }

    return Promise.reject(error);
  }
);

export const authService = {
  login: (email: string, password: string, tenantSlug: string) =>
    apiClient.post('/v1/auth/login', { email, password, tenantSlug }),
  refresh: () => apiClient.post('/v1/auth/refresh'),
  logout: () => apiClient.post('/v1/auth/logout'),
  getCurrentUser: () => apiClient.get('/v1/auth/me'),
};

export const workflowService = {
  list: (page = 1, pageSize = 20, status?: string) =>
    apiClient.get('/v1/workflows', { params: { pageNumber: page, pageSize, status } }),
  get: (id: string) => apiClient.get(`/v1/workflows/${id}`),
  create: (data: { name: string; description?: string }) =>
    apiClient.post('/v1/workflows', data),
  update: (id: string, data: { name?: string; description?: string; stepsJson?: string }) =>
    apiClient.put(`/v1/workflows/${id}`, data),
  publish: (id: string) => apiClient.post(`/v1/workflows/${id}/publish`),
  archive: (id: string) => apiClient.post(`/v1/workflows/${id}/archive`),
  export: (id: string) => apiClient.get(`/v1/workflows/${id}/export`),
};

export const instanceService = {
  start: (workflowDefinitionId: string, dataJson?: string) =>
    apiClient.post('/v1/instances', { workflowDefinitionId, dataJson }),
  list: (page = 1, pageSize = 20, status?: string) =>
    apiClient.get('/v1/instances', { params: { pageNumber: page, pageSize, status } }),
  get: (id: string) => apiClient.get(`/v1/instances/${id}`),
  cancel: (id: string) => apiClient.post(`/v1/instances/${id}/cancel`),
};

export const taskService = {
  getMyTasks: () => apiClient.get('/v1/tasks/my'),
  get: (id: string) => apiClient.get(`/v1/tasks/${id}`),
  complete: (id: string, result: string, formData?: string) =>
    apiClient.post(`/v1/tasks/${id}/complete`, { result, formData }),
  reassign: (id: string, newAssigneeUserId: string) =>
    apiClient.post(`/v1/tasks/${id}/reassign`, { newAssigneeUserId }),
};

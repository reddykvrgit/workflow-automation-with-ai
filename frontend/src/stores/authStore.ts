import { create } from 'zustand';
import { immer } from 'zustand/middleware/immer';
import { authService, setAccessToken } from '../services/api';

interface User {
  userId: string;
  email: string;
  tenantId: string;
  roles: string[];
}

interface AuthState {
  isAuthenticated: boolean;
  user: User | null;
  loading: boolean;
  error: string | null;
  login: (email: string, password: string, tenantSlug: string) => Promise<void>;
  logout: () => Promise<void>;
  clearError: () => void;
}

export const useAuthStore = create<AuthState>()(
  immer((set) => ({
    isAuthenticated: false,
    user: null,
    loading: false,
    error: null,

    login: async (email: string, password: string, tenantSlug: string) => {
      set((state) => {
        state.loading = true;
        state.error = null;
      });

      try {
        const response = await authService.login(email, password, tenantSlug);
        const { accessToken } = response.data;
        setAccessToken(accessToken);

        const userResponse = await authService.getCurrentUser();
        const user = userResponse.data;

        set((state) => {
          state.isAuthenticated = true;
          state.user = user;
          state.loading = false;
        });
      } catch (error: unknown) {
        const message = error instanceof Error ? error.message : 'Login failed';
        set((state) => {
          state.error = message;
          state.loading = false;
        });
        throw error;
      }
    },

    logout: async () => {
      try {
        await authService.logout();
      } catch {
        // Ignore logout errors
      } finally {
        setAccessToken(null);
        set((state) => {
          state.isAuthenticated = false;
          state.user = null;
        });
      }
    },

    clearError: () => {
      set((state) => {
        state.error = null;
      });
    },
  }))
);

# Workflow Automation - Frontend

React 18 + TypeScript UI for the Workflow Automation Platform.

## Features

- **Authentication**: Login with email/password and tenant slug
- **Dashboard**: Overview of tasks and workflow statistics
- **Task Inbox**: List and complete assigned tasks
- **Workflow Designer**: Visual workflow builder (placeholder)
- **State Management**: Zustand for global auth state
- **API Client**: Axios with JWT interceptors and automatic token refresh

## Project Structure

```
src/
├── components/       # Reusable React components
├── pages/           # Application pages (Login, Dashboard, etc.)
├── services/        # API client and service layer
├── stores/          # Zustand state management stores
├── hooks/           # Custom React hooks
├── App.tsx          # Main app component with routing
└── main.tsx         # Entry point
```

## Installation

```bash
npm install
```

## Development

```bash
npm run dev
```

Runs at `http://localhost:3000` (proxies API calls to `https://localhost:5001`).

## Build

```bash
npm run build
```

Outputs to `dist/` directory.

## Key Components

### LoginPage
- Email, password, and tenant slug form
- JWT token storage in localStorage
- Automatic redirect to dashboard on success

### DashboardPage
- Task statistics cards
- Recent tasks list
- Quick overview of workflow activity

### TaskInboxPage
- List all assigned tasks
- Task completion with result/approval
- Status filtering and sorting

### WorkflowDesignerPage
- Visual workflow creation (placeholder)
- Step management
- Workflow publishing to Draft status

## API Integration

All API calls use the centralized `apiClient` from `services/api.ts`:

```typescript
import { apiClient, authService, taskService } from './services/api';

// Automatic JWT injection
const tasks = await apiClient.get('/v1/tasks/my-tasks');

// Automatic token refresh on 401
// Fallback to login if refresh fails
```

## State Management

Global auth state via Zustand:

```typescript
import { useAuthStore } from './stores/authStore';

const { isAuthenticated, user, login, logout } = useAuthStore();
```

## Environment Variables

Create `.env.local`:

```
REACT_APP_API_URL=https://localhost:5001
```

## Deployment

1. Build the application: `npm run build`
2. Serve `dist/` directory with any static web server
3. Configure API proxy to backend

## Notes

- JWT tokens stored in localStorage (consider using secure httpOnly cookies in production)
- Refresh tokens use httpOnly cookies (set by server)
- CORS configured on backend (see `.env` variables)
- WebSocket support for real-time task updates (placeholder for future enhancement)

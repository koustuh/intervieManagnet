# Interview Management System - Frontend

React 18+ application with hooks, functional components, and responsive UI

## Getting Started

### Prerequisites
- Node.js 18+ 
- npm or yarn

### Installation

1. Navigate to the frontend folder:
```bash
cd InterviewManagement.Frontend
```

2. Install dependencies:
```bash
npm install
```

### Running the Application

Development:
```bash
npm run dev
```

Build for production:
```bash
npm run build
```

Preview production build:
```bash
npm run preview
```

## Features

- **Authentication**: Login/Register with JWT tokens
- **Protected Routes**: Role-based access control
- **Responsive Design**: Mobile-friendly UI
- **Drag & Drop**: Widget drag-and-drop capability (ready for implementation)
- **Charts & Analytics**: Using Recharts for visualizations
- **API Integration**: Axios with interceptors for authentication

## Project Structure

- `/src/components` - React components
- `/src/pages` - Page components
- `/src/services` - API service layers
- `/src/hooks` - Custom React hooks
- `/src/context` - React Context for state management
- `/src/utils` - Utility functions
- `/src/styles` - CSS stylesheets

## Environment Variables

Create a `.env` file in the frontend root:

```
REACT_APP_API_URL=https://localhost:5001/api
```

## Technologies Used

- React 18
- React Router v6
- Axios
- Recharts
- React DND (for drag-and-drop)
- Vite (build tool)
- TypeScript support

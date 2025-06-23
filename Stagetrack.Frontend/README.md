# Stagetrack Frontend

A modern React frontend for the Stagetrack Warehouse Management System (WMS). Built with TypeScript, Vite, Tailwind CSS, and React Router.

## 🚀 Features

- **Modern React Stack**: Built with React 18, TypeScript, and Vite
- **Responsive Design**: Mobile-first design with Tailwind CSS
- **Authentication**: JWT-based authentication with protected routes
- **Modular Architecture**: Clean separation of concerns with contexts, services, and components
- **API Integration**: Axios-based API client for backend communication
- **Toast Notifications**: User feedback with react-hot-toast
- **Icon System**: Lucide React icons for consistent UI

## 📋 Prerequisites

- Node.js 18+ 
- npm or yarn
- Backend modules running (see backend README)

## 🛠️ Installation

1. **Install dependencies:**
   ```bash
   npm install
   ```

2. **Start the development server:**
   ```bash
   npm run dev
   ```

3. **Open your browser:**
   The application will open automatically at `http://localhost:3000`

## 🏗️ Project Structure

```
src/
├── components/          # Reusable UI components
│   └── Layout.tsx      # Main layout with sidebar navigation
├── contexts/           # React contexts
│   └── AuthContext.tsx # Authentication state management
├── pages/              # Page components
│   ├── Login.tsx       # Authentication page
│   ├── Dashboard.tsx   # Main dashboard
│   ├── Projects.tsx    # Project management
│   ├── Tasks.tsx       # Task management
│   ├── Inventory.tsx   # Inventory management
│   ├── Orders.tsx      # Order management
│   └── Reports.tsx     # Analytics and reports
├── services/           # API services
│   └── api.ts         # Axios configuration and API helpers
├── types/              # TypeScript type definitions
│   └── index.ts       # Shared types and interfaces
├── App.tsx            # Main app component with routing
├── main.tsx           # Application entry point
└── index.css          # Global styles and Tailwind imports
```

## 🔧 Configuration

### Environment Variables

Create a `.env` file in the root directory:

```env
# API Base URLs (defaults to localhost)
VITE_USERS_API_URL=http://localhost:5178
VITE_TASKS_API_URL=http://localhost:5179
VITE_PROJECTS_API_URL=http://localhost:5180
VITE_INVENTORY_API_URL=http://localhost:5181
VITE_ORDERS_API_URL=http://localhost:5182
VITE_REPORTING_API_URL=http://localhost:5183
```

### Backend Integration

The frontend is configured to communicate with the following backend modules:

- **Users Module** (`:5178`) - Authentication and user management
- **Tasks Module** (`:5179`) - Task tracking and management
- **Projects Module** (`:5180`) - Project lifecycle management
- **Inventory Module** (`:5181`) - Inventory item tracking
- **Orders Module** (`:5182`) - Order processing
- **Reporting Module** (`:5183`) - Analytics and dashboards

## 🎨 UI Components

### Styled Components

The application uses Tailwind CSS with custom component classes:

- `.btn-primary` - Primary action buttons
- `.btn-secondary` - Secondary action buttons
- `.input-field` - Form input fields
- `.card` - Content containers

### Color Scheme

- **Primary**: Blue (`primary-600`)
- **Success**: Green (`green-600`)
- **Warning**: Orange (`orange-500`)
- **Error**: Red (`red-600`)
- **Neutral**: Gray scale

## 🔐 Authentication

The application uses JWT-based authentication:

1. **Login Flow**: Users authenticate via email/password
2. **Token Storage**: JWT tokens are stored in localStorage
3. **Protected Routes**: All pages except login require authentication
4. **Auto Logout**: Expired tokens automatically redirect to login

### Demo Credentials

For testing purposes, use these demo credentials:
- **Email**: `admin@stagetrack.com`
- **Password**: `admin123`

## 📱 Responsive Design

The application is fully responsive with:

- **Mobile-first approach**
- **Collapsible sidebar** on mobile devices
- **Touch-friendly interactions**
- **Optimized layouts** for all screen sizes

## 🚀 Available Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm run preview` - Preview production build
- `npm run lint` - Run ESLint

## 🔄 Development Workflow

1. **Start backend modules** (see backend README)
2. **Start frontend**: `npm run dev`
3. **Login** with demo credentials
4. **Navigate** through different modules
5. **Build** when ready: `npm run build`

## 📦 Dependencies

### Core Dependencies
- `react` - UI library
- `react-dom` - DOM rendering
- `react-router-dom` - Client-side routing
- `axios` - HTTP client
- `react-hot-toast` - Toast notifications
- `lucide-react` - Icon library

### Development Dependencies
- `typescript` - Type safety
- `vite` - Build tool
- `tailwindcss` - CSS framework
- `autoprefixer` - CSS vendor prefixes
- `postcss` - CSS processing
- `eslint` - Code linting

## 🎯 Next Steps

This is the initial frontend scaffolding. Future development should include:

1. **Complete API Integration** - Connect all pages to backend APIs
2. **Form Validation** - Add comprehensive form validation
3. **Error Handling** - Implement robust error boundaries
4. **Loading States** - Add loading indicators and skeletons
5. **Data Management** - Implement state management (Redux/Zustand)
6. **Testing** - Add unit and integration tests
7. **Performance** - Optimize bundle size and loading times

## 🤝 Contributing

1. Follow the existing code structure
2. Use TypeScript for all new code
3. Follow the established naming conventions
4. Add proper error handling
5. Test your changes thoroughly

## 📄 License

MIT License - see LICENSE file for details.

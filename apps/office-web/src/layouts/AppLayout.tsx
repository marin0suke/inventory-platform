// src/layouts/AppLayout.tsx
import { Outlet } from "react-router-dom";

export default function AppLayout() {
  return (
    <div className="min-h-screen flex flex-col">
      <header className="bg-gray-900 text-white p-4">
        <h1 className="text-xl font-semibold">Office Admin Panel</h1>
      </header>

      <main className="flex-grow p-4 bg-gray-50">
        <Outlet />
      </main>

      <footer className="bg-gray-200 text-sm text-center py-2">
        &copy; 2025 Inventory Platform
      </footer>
    </div>
  );
}

//phase 2.5 office ui - use Outlet.
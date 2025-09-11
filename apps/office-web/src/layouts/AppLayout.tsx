// src/layouts/AppLayout.tsx
import { Outlet, Link, useLocation } from "react-router-dom";

export default function AppLayout() {
  const location = useLocation();
  
  const isActive = (path: string) => {
    if (path === "/" && location.pathname === "/") return true;
    if (path !== "/" && location.pathname.startsWith(path)) return true;
    return false;
  };

  return (
    <div className="min-h-screen flex flex-col">
      <header className="bg-gray-900 text-white">
        <div className="container mx-auto px-4 py-4">
          <div className="flex items-center justify-between">
            <h1 className="text-xl font-semibold">Office Admin Panel</h1>
            
            <nav className="flex space-x-6">
              <Link
                to="/"
                className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${
                  isActive("/")
                    ? "bg-gray-700 text-white"
                    : "text-gray-300 hover:bg-gray-700 hover:text-white"
                }`}
              >
                Dashboard
              </Link>
              <Link
                to="/review"
                className={`px-3 py-2 rounded-md text-sm font-medium transition-colors ${
                  isActive("/review")
                    ? "bg-gray-700 text-white"
                    : "text-gray-300 hover:bg-gray-700 hover:text-white"
                }`}
              >
                Review Orders
              </Link>
            </nav>
          </div>
        </div>
      </header>

      <main className="flex-grow p-6 bg-gray-50">
        <div className="container mx-auto">
          <Outlet />
        </div>
      </main>

      <footer className="bg-gray-200 text-sm text-center py-3">
        &copy; 2025 Inventory Platform
      </footer>
    </div>
  );
}

//phase 2.5 office ui - use Outlet.
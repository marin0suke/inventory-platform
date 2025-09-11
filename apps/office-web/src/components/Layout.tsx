// src/components/Layout.tsx
import type { ReactNode } from "react";
import { Link } from "react-router-dom";

const Layout = ({ children }: { children: ReactNode }) => {
  return (
    <div>
      <header style={{ padding: "1rem", borderBottom: "1px solid #ccc" }}>
        <nav>
          <Link to="/" style={{ marginRight: "1rem" }}>Dashboard</Link>
          <Link to="/review">Review Orders</Link>
        </nav>
      </header>
      <main style={{ padding: "1rem" }}>{children}</main>
    </div>
  );
};

export default Layout;
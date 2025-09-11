import { useState } from "react";
import { BrowserRouter, Routes, Route } from "react-router-dom";
import Dashboard from "./pages/Dashboard";
import OrderReview from "./pages/OrderReview";
import NotFound from "./pages/NotFound";
import Layout from "./components/Layout";

const App = () => {
  const [msg, setMsg] = useState<string>("");

  async function pingBff() {
    const res = await fetch(`${import.meta.env.VITE_API_BASE}/api/ping`);
    const data = await res.json();
    setMsg(data.message);
  }

  return (
    <BrowserRouter>
      <Layout>
        <Routes>
          <Route path="/" element={<Dashboard />} />
          <Route path="/review" element={<OrderReview />} />
          <Route path="*" element={<NotFound />} />
        </Routes>
      </Layout>
    </BrowserRouter>
    
  );
}

export default App;

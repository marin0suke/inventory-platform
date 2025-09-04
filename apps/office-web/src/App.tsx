import { useState } from "react";

function App() {
  const [msg, setMsg] = useState<string>("");

  async function pingBff() {
    const res = await fetch(`${import.meta.env.VITE_API_BASE}/api/ping`);
    const data = await res.json();
    setMsg(data.message);
  }

  return (
    <div>
      <h1>Office Web</h1>
      <button onClick={pingBff}>Ping BFF</button>
      <p>{msg}</p>
    </div>
  );
}

export default App;

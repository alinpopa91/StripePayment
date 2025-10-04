import { useState, useEffect } from "react";
import {
  BrowserRouter as Router,
  Routes,
  Route,
  Navigate,
} from "react-router-dom";
import LoginForm from "./components/LoginForm";
import Dashboard from "./components/Dashboard";
import { setAuthToken } from "./api";
import Success from "./components/Success";
import Cancel from "./components/Cancel";
import Register from "./components/Register";
import FileStore from "./components/FileStore";
import SuccessFile from "./components/SuccessFile";

export default function App() {
  const [loggedIn, setLoggedIn] = useState(false);

  useEffect(() => {
    const token = localStorage.getItem("token");
    if (token) {
      setAuthToken(token);
      setLoggedIn(true);
    }
  }, []);

  return (
    <Router>
      <div style={{ padding: "2rem" }}>
        <Routes>
          <Route
            path="/"
            element={
              loggedIn ? (
                <Dashboard />
              ) : (
                <LoginForm onLogin={() => setLoggedIn(true)} />
              )
            }
          />
          <Route path="/success" element={<Success />} />
          <Route path="/cancel" element={<Cancel />} />
          <Route path="/register" element={<Register />} />
          <Route path="/file" element={<FileStore />} />
          <Route path="/success-file" element={<SuccessFile />} />
          <Route path="*" element={<Navigate to="/" />} />
        </Routes>
      </div>
    </Router>
  );
}

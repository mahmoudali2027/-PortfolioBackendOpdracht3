import { createContext, useContext, useEffect, useState } from "react";
import { getCurrentUser } from "../api/auth.js";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  async function refreshUser() {
    const currentUser = await getCurrentUser();
    setUser(currentUser);
  }

  useEffect(() => {
    let active = true;

    async function checkUser() {
      try {
        const currentUser = await getCurrentUser();

        if (active) {
          setUser(currentUser);
        }
      } catch {
        if (active) {
          setUser(null);
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    }

    checkUser();

    return () => {
      active = false;
    };
  }, []);

  const canEdit =
    user?.roles?.includes("Editor") ||
    user?.roles?.includes("Admin") ||
    false;

  return (
    <AuthContext.Provider
      value={{ user, loading, canEdit, refreshUser }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
import { useRef, useState } from "react";
import "./Toast.css";

interface ToastItem {
  id: number;
  message: string;
}

export function useToast() {
  const [toasts, setToasts] = useState<ToastItem[]>([]);
  const timeoutRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  const showToast = (message: string) => {
    const id = Date.now();
    if (timeoutRef.current) {
      clearTimeout(timeoutRef.current);
    }
    setToasts([{ id, message }]);

    timeoutRef.current = setTimeout(() => {
      setToasts((prev) => prev.filter((t) => t.id !== id));
    }, 8000);
  };


  const ToastContainer = () => (
    <div className="ll-toast-container">
      {toasts.map((toast) => (
        <div key={toast.id} className="ll-toast" role="status">
          {toast.message}
        </div>
      ))}
    </div>
  );

  return { showToast, ToastContainer };
}

import { useRef, useState } from "react";
import Button from 'react-bootstrap/Button';
import Col from 'react-bootstrap/Col';
import Row from 'react-bootstrap/Row';
import Toast from 'react-bootstrap/Toast';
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
    <div className="toast-container">
      {toasts.map((toast) => (
        <Row key={toast.id}>
          <Toast>
            <Toast.Body>{toast.message}</Toast.Body>
          </Toast>
        </Row>
      ))}
    </div>
  );

  return { showToast, ToastContainer };
}

import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { SendLocalNotifications } from './Notification';

const OriginalNotification = globalThis.Notification;

afterEach(() => {
  Object.defineProperty(globalThis, 'Notification', {
    configurable: true,
    value: OriginalNotification,
  });
});

describe('SendLocalNotifications', () => {
  beforeEach(() => {
    vi.restoreAllMocks();
  });

  it('reports when Notification is unsupported', async () => {
    Object.defineProperty(window, 'Notification', {
      configurable: true,
      value: undefined,
    });
    // Remove from window and global for 'in' check
    // @ts-expect-error intentional
    delete (window as any).Notification;
    expect(await SendLocalNotifications('t', 'b')).toBe('Notifications are not supported.');
  });

  it('respects onlyIfGranted when permission is missing', async () => {
    class MockNotification {
      static permission: NotificationPermission = 'denied';
      static requestPermission = vi.fn();
      constructor(public title: string, public options?: NotificationOptions) {}
    }
    Object.defineProperty(window, 'Notification', {
      configurable: true,
      writable: true,
      value: MockNotification,
    });

    expect(await SendLocalNotifications('t', 'b', true)).toBe(
      'Notification permission is not granted.'
    );
  });

  it('creates a notification when already granted', async () => {
    const ctor = vi.fn();
    class MockNotification {
      static permission: NotificationPermission = 'granted';
      static requestPermission = vi.fn();
      constructor(title: string, options?: NotificationOptions) {
        ctor(title, options);
      }
    }
    Object.defineProperty(window, 'Notification', {
      configurable: true,
      writable: true,
      value: MockNotification,
    });

    await expect(SendLocalNotifications('Hello', 'World')).resolves.toBe(
      'Local notification displayed!'
    );
    expect(ctor).toHaveBeenCalledWith('Hello', expect.objectContaining({ body: 'World' }));
  });

  it('returns denied message when permission is denied', async () => {
    class MockNotification {
      static permission: NotificationPermission = 'denied';
      static requestPermission = vi.fn();
      constructor() {}
    }
    Object.defineProperty(window, 'Notification', {
      configurable: true,
      writable: true,
      value: MockNotification,
    });

    expect(await SendLocalNotifications('t', 'b')).toBe(
      'Notification permission denied. Please enable it in browser settings.'
    );
  });
});

import { vi } from 'vitest';

export const mockPush = vi.fn();
export const mockReplace = vi.fn();
export const mockPrefetch = vi.fn();
export const mockBack = vi.fn();

export function useRouter() {
  return {
    push: mockPush,
    replace: mockReplace,
    prefetch: mockPrefetch,
    back: mockBack,
  };
}

export function usePathname() {
  return '/';
}

export function useParams<T extends Record<string, string>>() {
  return {} as T;
}

export function useSearchParams() {
  return new URLSearchParams();
}

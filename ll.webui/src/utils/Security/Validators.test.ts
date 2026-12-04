import { describe, it, expect } from 'vitest';
import { IsValidEmail, IsValidPassword } from './Validators';

describe('IsValidEmail', () => {
  it('accepts a normal email', () => {
    expect(IsValidEmail('user@example.com')).toBe(true);
  });

  it('rejects empty and whitespace', () => {
    expect(IsValidEmail('')).toBe(false);
    expect(IsValidEmail('   ')).toBe(false);
  });

  it('rejects malformed addresses', () => {
    expect(IsValidEmail('not-an-email')).toBe(false);
    expect(IsValidEmail('user@')).toBe(false);
    expect(IsValidEmail('@example.com')).toBe(false);
  });
});

describe('IsValidPassword', () => {
  it('requires an uppercase letter and a symbol', () => {
    expect(IsValidPassword('Password!')).toBe(true);
  });

  it('rejects passwords missing uppercase or symbol', () => {
    expect(IsValidPassword('password!')).toBe(false);
    expect(IsValidPassword('Password')).toBe(false);
    expect(IsValidPassword('')).toBe(false);
  });
});

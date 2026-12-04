import { describe, it, expect } from 'vitest';
import { getYouTubeEmbedUrl } from './youtube';

describe('getYouTubeEmbedUrl', () => {
  it('converts youtube.com watch urls', () => {
    expect(getYouTubeEmbedUrl('https://www.youtube.com/watch?v=abc123')).toBe(
      'https://www.youtube.com/embed/abc123'
    );
  });

  it('converts youtu.be short urls', () => {
    expect(getYouTubeEmbedUrl('https://youtu.be/abc123')).toBe(
      'https://www.youtube.com/embed/abc123'
    );
  });

  it('returns empty for invalid or non-youtube urls', () => {
    expect(getYouTubeEmbedUrl('not-a-url')).toBe('');
    expect(getYouTubeEmbedUrl('https://example.com/watch?v=abc')).toBe('');
  });
});

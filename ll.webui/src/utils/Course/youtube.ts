export function getYouTubeEmbedUrl(url: string): string {
  try {
    const urlObj = new URL(url);

    if (urlObj.hostname.includes('youtube.com')) {
      return `https://www.youtube.com/embed/${urlObj.searchParams.get('v')}`;
    }

    if (urlObj.hostname.includes('youtu.be')) {
      return `https://www.youtube.com/embed${urlObj.pathname}`;
    }

    return '';
  } catch {
    return '';
  }
}

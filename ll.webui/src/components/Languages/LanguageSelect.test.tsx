import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import LanguageSelect from './LanguageSelect';

const languages = [
  { id: 1, name: 'English' },
  { id: 2, name: 'Spanish' },
  { id: 3, name: 'French' },
];

describe('LanguageSelect', () => {
  it('filters and excludes languages', async () => {
    const user = userEvent.setup();
    const onChange = vi.fn();

    render(
      <LanguageSelect
        label="Known"
        searchLabel="Search"
        languages={languages}
        value={1}
        excludeId={3}
        onChange={onChange}
      />
    );

    expect(screen.queryByRole('button', { name: 'French' })).not.toBeInTheDocument();
    await user.type(screen.getByLabelText('Search'), 'span');
    expect(screen.getByRole('button', { name: 'Spanish' })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'English' })).not.toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'Spanish' }));
    expect(onChange).toHaveBeenCalledWith(2);
  });
});

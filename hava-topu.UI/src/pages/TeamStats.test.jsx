import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import TeamStats from './TeamStats';
import { api } from '../api';
import { BrowserRouter } from 'react-router-dom';

// Mock API
vi.mock('../api', () => ({
    api: {
        getTeamOverall: vi.fn(),
        getTeamLocation: vi.fn(),
        getTeamLast5: vi.fn(),
    }
}));

// Mock StatsTable to verify props
// Displaying which function is passed can be done by rendering a specialized ID or Text
vi.mock('../components/StatsTable', () => ({
    default: ({ fetchFunction }) => (
        <div data-testid="stats-table">
            StatsTable Mock
            {fetchFunction === api.getTeamOverall && <span data-testid="fn-overall">Overall</span>}
            {fetchFunction === api.getTeamLocation && <span data-testid="fn-location">Location</span>}
            {fetchFunction === api.getTeamLast5 && <span data-testid="fn-last5">Last5</span>}
        </div>
    )
}));

// Mock useNavigate setup (though not heavily used if we mock StatsTable)
const mockNavigate = vi.fn();
vi.mock('react-router-dom', async () => {
    const actual = await vi.importActual('react-router-dom');
    return {
        ...actual,
        useNavigate: () => mockNavigate,
    };
});

const renderPage = () => {
    return render(
        <BrowserRouter>
            <TeamStats />
        </BrowserRouter>
    );
};

describe('TeamStats Page', () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    it('renders with Overall stats by default', () => {
        renderPage();
        expect(screen.getByText('Takım İstatistikleri')).toBeInTheDocument();
        expect(screen.getByTestId('stats-table')).toBeInTheDocument();
        expect(screen.getByTestId('fn-overall')).toBeInTheDocument();
    });

    it('switches to Location stats when Loc tab clicked', () => {
        renderPage();
        const tab = screen.getByText('Konum');
        fireEvent.click(tab);

        expect(screen.getByTestId('fn-location')).toBeInTheDocument();
        expect(screen.queryByTestId('fn-overall')).not.toBeInTheDocument();
    });

    it('switches to Last 5 stats when Last 5 tab clicked', () => {
        renderPage();
        const tab = screen.getByText('Son 5');
        fireEvent.click(tab);

        expect(screen.getByTestId('fn-last5')).toBeInTheDocument();
    });
});

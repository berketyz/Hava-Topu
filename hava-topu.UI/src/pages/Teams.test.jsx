import { render, screen, waitFor } from '@testing-library/react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import userEvent from '@testing-library/user-event';
import Teams from './Teams';
import { api } from '../api';
import { BrowserRouter } from 'react-router-dom';

// Mock API
vi.mock('../api', () => ({
    api: {
        getStandings: vi.fn(),
    }
}));

// Mock useNavigate
const mockNavigate = vi.fn();
vi.mock('react-router-dom', async () => {
    const actual = await vi.importActual('react-router-dom');
    return {
        ...actual,
        useNavigate: () => mockNavigate,
    };
});

const mockData = [
    { id: 1, teamCode: 'BOS', teamName: 'Boston Celtics', conference: 'East' },
    { id: 2, teamCode: 'MIA', teamName: 'Miami Heat', conference: 'East' },
    { id: 3, teamCode: 'LAL', teamName: 'Los Angeles Lakers', conference: 'West' },
    { id: 4, teamCode: 'GSW', teamName: 'Golden State Warriors', conference: 'West' },
];

const renderTeams = () => {
    return render(
        <BrowserRouter>
            <Teams />
        </BrowserRouter>
    );
};

describe('Teams Component', () => {
    beforeEach(() => {
        vi.clearAllMocks();
        api.getStandings.mockResolvedValue({ data: mockData });
    });

    it('renders East and West sections', async () => {
        renderTeams();

        await waitFor(() => {
            expect(screen.getByText('DOĞU KONFERANSI')).toBeInTheDocument();
            expect(screen.getByText('BATI KONFERANSI')).toBeInTheDocument();
        });
    });

    it('renders team cards correctly', async () => {
        renderTeams();

        await waitFor(() => {
            expect(screen.getByText('Boston Celtics')).toBeInTheDocument();
            expect(screen.getByText('Los Angeles Lakers')).toBeInTheDocument();
        });

        // Check counts? 
        // We have 2 East, 2 West in mock.
        // screen.getAllByRole('img') might find 4 logos.
    });

    it('navigates to team details on click', async () => {
        const user = userEvent.setup();
        renderTeams();

        const boston = await screen.findByText('Boston Celtics');

        // Material UI CardActionArea creates a button
        // Or we can click the text?
        // Let's click the card containing 'Boston Celtics'
        // Closest button or just the text
        await user.click(boston);

        await waitFor(() => {
            expect(mockNavigate).toHaveBeenCalledWith('/team/BOS');
        });
    });
});

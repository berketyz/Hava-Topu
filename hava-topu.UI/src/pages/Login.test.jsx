import { render, screen, waitFor } from '@testing-library/react';
import { describe, it, expect, vi, beforeEach } from 'vitest';
import userEvent from '@testing-library/user-event';
import Login from './Login';
import { useAuth } from '../context/AuthContext';
import { BrowserRouter } from 'react-router-dom';

// Mock useNavigate
const mockNavigate = vi.fn();
vi.mock('react-router-dom', async () => {
    const actual = await vi.importActual('react-router-dom');
    return {
        ...actual,
        useNavigate: () => mockNavigate,
    };
});

// Mock AuthContext hook
const { mockLogin, mockRegister } = vi.hoisted(() => ({
    mockLogin: vi.fn(),
    mockRegister: vi.fn()
}));

vi.mock('../context/AuthContext', () => ({
    useAuth: () => ({
        login: mockLogin,
        register: mockRegister
    })
}));

const renderLogin = () => {
    return render(
        <BrowserRouter>
            <Login />
        </BrowserRouter>
    );
};

describe('Login Component', () => {
    beforeEach(() => {
        vi.clearAllMocks();
        mockLogin.mockResolvedValue({ success: true });
        mockRegister.mockResolvedValue({ success: true });
    });

    it('renders login form by default', () => {
        renderLogin();
        expect(screen.getByLabelText(/Kullanıcı Adı/i)).toBeInTheDocument();
        expect(screen.getByLabelText(/Şifre/i)).toBeInTheDocument();
        expect(screen.getByRole('button', { name: /Giriş Yap/i })).toBeInTheDocument();
    });

    it('calls login function with correct credentials', async () => {
        const user = userEvent.setup();
        renderLogin();

        // Ensure mock is set up
        mockLogin.mockResolvedValue({ success: true });

        const usernameInput = screen.getByLabelText(/Kullanıcı Adı/i);
        const passwordInput = screen.getByLabelText(/Şifre/i);
        const submitButton = screen.getByRole('button', { name: /Giriş Yap/i });

        await user.type(usernameInput, 'testuser');
        await user.type(passwordInput, 'password123');
        await user.click(submitButton);

        await waitFor(() => {
            expect(mockLogin).toHaveBeenCalledWith('testuser', 'password123');
        });
    });

    it('navigates to home on successful login', async () => {
        const user = userEvent.setup();
        renderLogin();

        const submitButton = screen.getByRole('button', { name: /Giriş Yap/i });
        const usernameInput = screen.getByLabelText(/Kullanıcı Adı/i);
        const passwordInput = screen.getByLabelText(/Şifre/i);

        await user.type(usernameInput, 'testuser');
        await user.type(passwordInput, 'password123');
        await user.click(submitButton);

        await waitFor(() => {
            expect(mockNavigate).toHaveBeenCalledWith('/');
        });
    });

    it('displays error message on failed login', async () => {
        const user = userEvent.setup();
        mockLogin.mockResolvedValue({ success: false, message: 'Invalid credentials' });
        renderLogin();

        const usernameInput = screen.getByLabelText(/Kullanıcı Adı/i);
        const passwordInput = screen.getByLabelText(/Şifre/i);
        const submitButton = screen.getByRole('button', { name: /Giriş Yap/i });

        await user.type(usernameInput, 'wrong');
        await user.type(passwordInput, 'wrong');
        await user.click(submitButton);

        await waitFor(() => {
            expect(screen.getByText('Invalid credentials')).toBeInTheDocument();
        });
    });

    it('switches to register tab and calls register', async () => {
        const user = userEvent.setup();
        renderLogin();

        // Switch to Register tab
        const registerTab = screen.getByRole('tab', { name: 'Kayıt Ol' });
        await user.click(registerTab);

        // Find Register button (submit button)
        const regButton = await screen.findByRole('button', { name: 'Kayıt Ol' });

        const usernameInput = screen.getByLabelText(/Kullanıcı Adı/i);
        const passwordInput = screen.getByLabelText(/Şifre/i);

        await user.type(usernameInput, 'newuser');
        await user.type(passwordInput, 'newpass');

        await user.click(regButton);

        await waitFor(() => {
            expect(mockRegister).toHaveBeenCalledWith('newuser', 'newpass');
        });
    });
});

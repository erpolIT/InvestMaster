// LoginPage.jsx
import React, {useContext, useState} from 'react';
import useAuth from '../../hooks/useAuth';
import { useNavigate, useLocation } from 'react-router-dom';
import './LoginPage.css';
import apiClient from '../../api/axios'; 
import loginImage from '../../assets/img/pexels-photo-7947629.jpeg';
import {Link} from "react-router"; 

const LoginPage = () => {
    const { setAuth } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();
    const from = location.state?.from?.pathname || "/dashboard";

    const [formData, setFormData] = useState({
        email: '',
        password: '',
    });
    const [error, setError] = useState('');
    const [isLoading, setIsLoading] = useState(false);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError('');
        setIsLoading(true);

        try {
            const response = await apiClient.post('/auth/login', formData);

            const accessToken = response.data.token;
            const user = response.data.user;

            setAuth({ accessToken, user });

            setFormData({ email: '', password: '' });

            navigate(from, { replace: true });

        } catch (err) {
            if (!err?.response) {
                setError('Brak odpowiedzi od serwera. Sprawdź połączenie.');
            } else if (err.response?.status === 401) {
                setError('Nieprawidłowy email lub hasło.');
            } else {
                setError('Logowanie nie powiodło się. Spróbuj ponownie.');
            }
        } finally {
            setIsLoading(false);
        }
    };
    

    return (
        <div className="container">
            <div className="row justify-content-center">
                <div className="col-md-9 col-lg-12 col-xl-10">
                    <div className="card shadow-lg o-hidden border-0 my-5">
                        <div className="card-body p-0">
                            <div className="row">
                                <div className="col-lg-6 d-none d-lg-flex">
                                    <div
                                        className="flex-grow-1 bg-login-image"
                                        style={{ backgroundImage: `url(${loginImage})` }}
                                    />
                                </div>
                                <div className="col-lg-6">
                                    <div className="p-5">
                                        <div className="text-center">
                                            <h4 className="text-dark mb-4">Welcome Back!</h4>
                                        </div>
                                        {error && (
                                            <div className="alert alert-danger" role="alert">
                                                {error}
                                            </div>
                                        )}
                                        <form className="user"  onSubmit={(e) => {
                                            console.log("Form submitted");
                                            handleSubmit(e);
                                        }} >
                                            <div className="mb-3">
                                                <input
                                                    className="form-control form-control-user"
                                                    type="email"
                                                    id="exampleInputEmail"
                                                    name="email"
                                                    value={formData.email}
                                                    onChange={handleChange}
                                                    placeholder="Enter Email Address..."
                                                />
                                            </div>
                                            <div className="mb-3">
                                                <input
                                                    className="form-control form-control-user"
                                                    type="password"
                                                    id="exampleInputPassword"
                                                    name="password"
                                                    value={formData.password}
                                                    onChange={handleChange}
                                                    placeholder="Password"
                                                />
                                            </div>
                                            <div className="mb-3">
                                                <div className="custom-checkbox small">
                                                    <div className="form-check">
                                                        <input
                                                            className="form-check-input"
                                                            type="checkbox"
                                                            id="formCheck-1"
                                                            name="rememberMe"
                                                            checked={formData.rememberMe}
                                                            onChange={handleChange}
                                                        />
                                                        <label className="form-check-label" htmlFor="formCheck-1">
                                                            Remember Me
                                                        </label>
                                                    </div>
                                                </div>
                                            </div>
                                            <button
                                                className="btn btn-primary d-block btn-user w-100"
                                                type="submit"
                                            >
                                                Login
                                            </button>
                                            <hr />
                                            <button
                                                className="btn btn-primary d-block btn-google btn-user w-100 mb-2"
                                                type="button"
                                                onClick={() => {/* Dodaj obsługę logowania przez Google */}}
                                            >
                                                <i className="fab fa-google"></i>&nbsp; Login with Google
                                            </button>
                                            <button
                                                className="btn btn-primary d-block btn-facebook btn-user w-100"
                                                type="button"
                                                onClick={() => {/* Dodaj obsługę logowania przez Facebook */}}
                                            >
                                                <i className="fab fa-facebook-f"></i>&nbsp; Login with Facebook
                                            </button>
                                            <hr />
                                        </form>
                                        <div className="text-center">
                                            <a className="small" href="forgot-password.html">Forgot Password?</a>
                                        </div>
                                        <div className="text-center">
                                            <Link className="small" to="/register">Create an Account!</Link>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default LoginPage;
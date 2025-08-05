import { useEffect } from 'react';
import useAuth from './useAuth';
import apiClient from '../api/axios'; // Importujemy naszą GŁÓWNĄ instancję Axios

const useAxiosPrivate = () => {
    const { auth, setAuth } = useAuth();

    useEffect(() => {
        const requestIntercept = apiClient.interceptors.request.use(
            config => {
                if (!config.headers['Authorization']) {
                    config.headers['Authorization'] = `Bearer ${auth?.accessToken}`;
                }
                return config;
            },
            error => Promise.reject(error)
        );
        const responseIntercept = apiClient.interceptors.response.use(
            response => response,
            async (error) => {
                const originalRequest = error.config;
                if (error.response?.status === 401 && !originalRequest._retry) {
                    originalRequest._retry = true; // Ustawiamy flagę, że już próbujemy.
                    try {
                        const refreshResponse = await apiClient.post('/auth/refresh');
                        const newAccessToken = refreshResponse.data.accessToken;

                        setAuth(prev => ({ ...prev, accessToken: newAccessToken }));
                        originalRequest.headers['Authorization'] = `Bearer ${newAccessToken}`;

                        return apiClient(originalRequest);
                    } catch (refreshError) {
                        console.error('Refresh token invalid', refreshError);
                        setAuth(null); 
                        return Promise.reject(refreshError);
                    }
                }
                return Promise.reject(error);
            }
        );
        
        return () => {
            apiClient.interceptors.request.eject(requestIntercept);
            apiClient.interceptors.response.eject(responseIntercept);
        };
    }, [auth, setAuth]);

    return apiClient;
};

export default useAxiosPrivate;
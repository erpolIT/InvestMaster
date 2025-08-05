import { Outlet } from 'react-router-dom';
import { useState, useEffect } from 'react';
import useAuth from '../../hooks/useAuth';
import apiClient from '../../api/axios';

const PersistLogin = () => {
    const [isLoading, setIsLoading] = useState(true);
    const { auth, setAuth } = useAuth();

    useEffect(() => {
        let isMounted = true;

        const verifyRefreshToken = async () => {
            try {
                const response = await apiClient.post('/auth/refresh');
                setAuth(prev => ({ ...prev, accessToken: response.data.accessToken }));
            } catch (err) {
                console.error(err);
            } finally {
                isMounted && setIsLoading(false);
            }
        };

        !auth?.accessToken ? verifyRefreshToken() : setIsLoading(false);

        return () => isMounted = false;
    }, []);
    
    return (
        <>
            {isLoading
                ? <p>Ładowanie sesji...</p>
                : <Outlet />
            }
        </>
    );
};

export default PersistLogin;
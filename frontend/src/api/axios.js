import axios from 'axios';

const BASE_URL = 'http://localhost:5000/api'; // Na razie zahardkodujmy, potem można przenieść do .env

export default axios.create({
    baseURL: BASE_URL,
    // Kluczowa opcja, aby Axios wysyłał ciasteczka (np. z Refresh Tokenem)
    // przy każdym zapytaniu do API. Bez tego ciasteczka nie zostaną wysłane.
    withCredentials: true
});
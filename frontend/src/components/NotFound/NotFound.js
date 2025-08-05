import { Link } from 'react-router-dom';

const NotFound = () => {
    return (
        <div style={{ textAlign: 'center', marginTop: '50px' }}>
            <h1>404 - Strona nie została znaleziona</h1>
            <p>Przepraszamy, strona, której szukasz, nie istnieje.</p>
            <Link to="/">Wróć na stronę główną</Link>
        </div>
    );
};

export default NotFound;
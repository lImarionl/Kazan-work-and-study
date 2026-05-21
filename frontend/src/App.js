import React, { useState } from 'react';
import './index.css';
import Auth from './Auth';
import Profile from './Profile';
import PlaceList from './PlaceList';
import { useNotification } from './NotificationContext';
import { MapPin, Search, User, LogOut, Home } from 'lucide-react';

function App() {
  const [token, setToken] = useState(localStorage.getItem('jwtToken'));
  const [view, setView] = useState('home'); // 'home', 'places', 'profile'
  const { addNotification } = useNotification();

  const handleLogin = (newToken) => {
    localStorage.setItem('jwtToken', newToken);
    setToken(newToken);
  };

  const handleLogout = () => {
    localStorage.removeItem('jwtToken');
    setToken(null);
    setView('home');
    addNotification('Вы вышли из системы', 'success');
  };

  if (!token) {
    return <Auth onLogin={handleLogin} />;
  }

  const renderView = () => {
    switch (view) {
      case 'profile':
        return <Profile token={token} onBack={() => setView('home')} />;
      case 'places':
        return <PlaceList token={token} onBack={() => setView('home')} />;
      default:
        return (
          <div style={{ display: 'flex', flexDirection: 'column', justifyContent: 'center', alignItems: 'center', minHeight: '100vh', textAlign: 'center', padding: '2rem' }}>
            <h1 style={{ fontSize: '4.5rem', marginBottom: '1.5rem', lineHeight: '1.1', fontWeight: '900', color: '#0f172a' }}>
              Идеальное место<br />
              <span className="text-gradient">для продуктивности</span>
            </h1>
            <p style={{ fontSize: '1.35rem', color: '#64748b', maxWidth: '650px', margin: '0 auto 3rem', lineHeight: '1.6' }}>
              Умная рекомендательная система для поиска коворкингов, библиотек и кофеен в Казани, идеально подходящих под ваши задачи.
            </p>
            <button className="primary" onClick={() => setView('places')} style={{ fontSize: '1.3rem', padding: '1.25rem 3rem', display: 'flex', alignItems: 'center', gap: '0.75rem', margin: '0 auto' }}>
              <Search size={24} /> Найти место
            </button>
          </div>
        );
    }
  };

  return (
    <div className="app-layout">
      <aside className="sidebar">
        <div style={{ fontSize: '1.5rem', fontWeight: '900', display: 'flex', alignItems: 'center', gap: '0.5rem', marginBottom: '3rem', color: '#0f172a' }}>
          <MapPin className="text-gradient" size={28} /> Work&Study
        </div>
        
        <nav style={{ display: 'flex', flexDirection: 'column', gap: '0.5rem', flex: 1 }}>
          <button className={`nav-button ${view === 'home' ? 'active' : ''}`} onClick={() => setView('home')}>
            <Home size={20} /> Главная
          </button>
          <button className={`nav-button ${view === 'places' ? 'active' : ''}`} onClick={() => setView('places')}>
            <Search size={20} /> Подбор мест
          </button>
          <button className={`nav-button ${view === 'profile' ? 'active' : ''}`} onClick={() => setView('profile')}>
            <User size={20} /> Профиль
          </button>
          
          <button onClick={handleLogout} className="nav-button logout">
            <LogOut size={20} /> Выход
          </button>
        </nav>
      </aside>
      
      <main className="main-content">
        {renderView()}
      </main>
    </div>
  );
}

export default App;

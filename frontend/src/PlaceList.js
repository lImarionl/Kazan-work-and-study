import React, { useState, useEffect } from 'react';
import { YMaps, Map, Placemark } from '@pbe/react-yandex-maps';
import { apiService } from './apiService';
import { ENDPOINTS } from './apiConfig';
import { useNotification } from './NotificationContext';
import { MapPin, Wifi, Coffee, BatteryCharging, Search } from 'lucide-react';

const PlaceList = ({ token }) => {
  const [places, setPlaces] = useState([]);
  const [recommendations, setRecommendations] = useState([]);
  const [loading, setLoading] = useState(true);
  
  const [userLocation, setUserLocation] = useState([55.796127, 49.106414]); // Kazan center default
  
  const [prefType, setPrefType] = useState('Any');
  const [maxBudget, setMaxBudget] = useState(500);
  const [needWifi, setNeedWifi] = useState(true);
  const [needFood, setNeedFood] = useState(false);
  const [prefNoise, setPrefNoise] = useState('Medium');

  const { addNotification } = useNotification();

  useEffect(() => {
    fetchPlaces();
  }, []);

  const fetchPlaces = async () => {
    try {
      const data = await apiService.get(ENDPOINTS.PLACE.LIST, token);
      setPlaces(data);
      setLoading(false);
    } catch (err) {
      addNotification(err.message, 'error');
      setLoading(false);
    }
  };

  const getRecommendations = async () => {
    try {
      setLoading(true);
      const req = {
        user_id: 1,
        preferred_type: prefType,
        max_budget: parseFloat(maxBudget),
        need_wifi: needWifi,
        need_food: needFood,
        preferred_noise_level: prefNoise,
        user_lat: userLocation[0],
        user_lon: userLocation[1],
        places: places
      };
      
      const response = await fetch(ENDPOINTS.ML.PREDICT, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(req)
      });
      
      const result = await response.json();
      setRecommendations(result.recommendations);
      setLoading(false);
      addNotification('Рекомендации обновлены!', 'success');
    } catch (err) {
      addNotification('Ошибка ML-сервиса', 'error');
      setLoading(false);
    }
  };

  const handleMapClick = (e) => {
    const coords = e.get('coords');
    setUserLocation(coords);
  };

  return (
    <div style={{ display: 'flex', height: '100vh', overflow: 'hidden' }}>
      
      {/* ЛЕВАЯ ЧАСТЬ - ОГРОМНАЯ КАРТА */}
      <div style={{ flex: '1', position: 'relative' }}>
        <YMaps>
          <Map 
            defaultState={{ center: userLocation, zoom: 13 }} 
            width="100%" 
            height="100%" 
            onClick={handleMapClick}
          >
            <Placemark 
              geometry={userLocation} 
              options={{ preset: 'islands#pinkDotIcon' }} 
              properties={{ balloonContent: 'Вы здесь' }} 
            />
            {places.map(p => (
               <Placemark 
                 key={p.id} 
                 geometry={[p.latitude, p.longitude]} 
                 options={{ preset: 'islands#blueCircleDotIcon' }} 
                 properties={{ balloonContent: p.name }} 
               />
            ))}
          </Map>
        </YMaps>
        
      </div>

      {/* ПРАВАЯ ЧАСТЬ - ФИЛЬТРЫ И РЕЗУЛЬТАТЫ */}
      <div style={{ width: '450px', background: 'var(--bg-color)', borderLeft: '1px solid var(--glass-border)', display: 'flex', flexDirection: 'column', boxShadow: '-10px 0 30px rgba(0,0,0,0.03)' }}>
        
        {/* Фильтры */}
        <div style={{ padding: '2rem', borderBottom: '1px solid rgba(0,0,0,0.05)', background: 'white' }}>
          <h2 style={{ fontSize: '1.75rem', marginBottom: '1.5rem', fontWeight: '800', color: '#0f172a' }}>Подбор места</h2>
          
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem', marginBottom: '1rem' }}>
            <div>
              <label style={{ display: 'block', marginBottom: '0.5rem', color: '#64748b', fontSize: '0.9rem', fontWeight: 600 }}>Тип места</label>
              <select value={prefType} onChange={e => setPrefType(e.target.value)} style={{ padding: '0.75rem' }}>
                <option value="Any">Любой</option>
                <option value="Library">Библиотека</option>
                <option value="Coworking">Коворкинг</option>
                <option value="Cafe">Кофейня</option>
              </select>
            </div>
            
            <div>
              <label style={{ display: 'block', marginBottom: '0.5rem', color: '#64748b', fontSize: '0.9rem', fontWeight: 600 }}>Уровень шума</label>
              <select value={prefNoise} onChange={e => setPrefNoise(e.target.value)} style={{ padding: '0.75rem' }}>
                <option value="Any">Любой</option>
                <option value="Low">Тихо</option>
                <option value="Medium">Умеренно</option>
                <option value="High">Шумно</option>
              </select>
            </div>
          </div>

          <div style={{ marginBottom: '1.5rem' }}>
            <label style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '0.5rem', color: '#64748b', fontSize: '0.9rem', fontWeight: 600 }}>
              Макс. бюджет <span>{maxBudget} руб.</span>
            </label>
            <input type="range" min="0" max="2000" step="100" value={maxBudget} onChange={e => setMaxBudget(e.target.value)} />
          </div>

          <div style={{ display: 'flex', gap: '1.5rem', marginBottom: '1.5rem' }}>
            <label style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', cursor: 'pointer', fontWeight: 600, color: '#0f172a' }}>
              <input type="checkbox" checked={needWifi} onChange={e => setNeedWifi(e.target.checked)} />
              Wi-Fi
            </label>
            <label style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', cursor: 'pointer', fontWeight: 600, color: '#0f172a' }}>
              <input type="checkbox" checked={needFood} onChange={e => setNeedFood(e.target.checked)} />
              Еда
            </label>
          </div>

          <button className="primary" onClick={getRecommendations} style={{ width: '100%', display: 'flex', justifyContent: 'center', alignItems: 'center', gap: '0.5rem' }}>
            <Search size={20} /> Подобрать
          </button>
        </div>

        {/* Результаты скроллируются */}
        <div style={{ flex: 1, overflowY: 'auto', padding: '1.5rem', background: '#f8fafc' }}>
          {loading ? (
            <div style={{ textAlign: 'center', padding: '3rem', color: '#fa709a', fontWeight: 'bold' }}>Анализируем варианты...</div>
          ) : recommendations.length > 0 ? (
            <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
              {recommendations.map(rec => {
                const place = places.find(p => p.id === rec.place_id);
                if (!place) return null;
                return (
                  <div key={rec.place_id} className="place-card" style={{ padding: '1.25rem', borderRadius: '1rem', cursor: 'pointer' }}>
                    <div style={{ width: '100%', height: '120px', borderRadius: '0.75rem', overflow: 'hidden', marginBottom: '1rem' }}>
                      <img 
                        src={place.imageUrl.startsWith('http') ? place.imageUrl : `http://localhost:5100${place.imageUrl}`} 
                        alt={place.name} 
                        style={{ width: '100%', height: '100%', objectFit: 'cover' }} 
                      />
                    </div>
                    
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '0.5rem' }}>
                      <h3 style={{ fontSize: '1.1rem', margin: 0, color: '#0f172a', fontWeight: '800' }}>{place.name}</h3>
                      <div style={{ background: rec.score > 80 ? 'var(--accent-gradient)' : rec.score > 50 ? '#f59e0b' : '#ef4444', color: 'white', padding: '0.2rem 0.6rem', borderRadius: '1rem', fontWeight: 'bold', fontSize: '0.8rem' }}>
                        {rec.score}%
                      </div>
                    </div>
                    
                    <p style={{ color: '#64748b', fontSize: '0.85rem', marginBottom: '1rem' }}>{place.address}</p>
                    
                    <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.75rem', marginBottom: '1rem', color: '#475569', fontSize: '0.85rem', fontWeight: 600 }}>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '0.25rem', color: '#fa709a' }}><MapPin size={14}/> {rec.distance_km} км</div>
                      {place.hasWifi && <div style={{ display: 'flex', alignItems: 'center', gap: '0.25rem' }}><Wifi size={14}/> Wi-Fi</div>}
                      {place.hasFood && <div style={{ display: 'flex', alignItems: 'center', gap: '0.25rem' }}><Coffee size={14}/> Еда</div>}
                      <div style={{ display: 'flex', alignItems: 'center', gap: '0.25rem' }}><BatteryCharging size={14}/> {place.powerOutletsRating}/5</div>
                    </div>

                    <div style={{ background: 'rgba(250, 112, 154, 0.05)', padding: '0.75rem', borderRadius: '0.5rem', fontSize: '0.85rem', borderLeft: '3px solid #fa709a', color: '#334155' }}>
                      {rec.reasoning}
                    </div>
                  </div>
                );
              })}
            </div>
          ) : (
            <div style={{ textAlign: 'center', padding: '3rem 1rem', color: '#64748b' }}>
              <Coffee size={48} style={{ margin: '0 auto 1rem', opacity: 0.2, color: '#fa709a' }} />
              <p>Укажите локацию и нажмите "Подобрать", чтобы найти лучшие места.</p>
            </div>
          )}
        </div>

      </div>
    </div>
  );
};

export default PlaceList;

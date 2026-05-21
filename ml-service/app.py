from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from typing import List
import pandas as pd
import numpy as np
from sklearn.ensemble import RandomForestRegressor
import os
import pickle
import math

app = FastAPI(
    title="МЛ Сервис: Места для учебы и работы",
    description="Микросервис рекомендаций мест в Казани",
    version="0.3.0"
)

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

class PlaceItem(BaseModel):
    id: int
    name: str
    type: str
    hasWifi: bool
    hasFood: bool
    noiseLevel: str
    averageCheck: float
    powerOutletsRating: float
    latitude: float
    longitude: float

class RecommendationRequest(BaseModel):
    user_id: int
    preferred_type: str
    max_budget: float
    need_wifi: bool
    need_food: bool
    preferred_noise_level: str
    user_lat: float
    user_lon: float
    places: List[PlaceItem]

MODEL_PATH = "ml_places_model.pkl"

def haversine_distance(lat1, lon1, lat2, lon2):
    R = 6371.0 # radius of earth in km
    dlat = math.radians(lat2 - lat1)
    dlon = math.radians(lon2 - lon1)
    a = math.sin(dlat / 2)**2 + math.cos(math.radians(lat1)) * math.cos(math.radians(lat2)) * math.sin(dlon / 2)**2
    c = 2 * math.atan2(math.sqrt(a), math.sqrt(1 - a))
    return R * c

def load_or_train_model():
    if os.path.exists(MODEL_PATH):
        print("Загрузка ранее обученной ML-модели...")
        with open(MODEL_PATH, "rb") as f:
            return pickle.load(f)

    print("Обучение ML-модели RandomForest...")
    np.random.seed(42)
    n_samples = 3000
    
    type_match = np.random.randint(0, 2, n_samples)
    budget_match = np.random.randint(0, 2, n_samples)
    noise_match = np.random.randint(0, 2, n_samples)
    wifi_match = np.random.randint(0, 2, n_samples)
    food_match = np.random.randint(0, 2, n_samples)
    dist = np.random.uniform(0.1, 15.0, n_samples)
    power_rating = np.random.uniform(1.0, 5.0, n_samples)
    
    base_score = 20
    score = (base_score + type_match * 20 + budget_match * 20 + noise_match * 10 + 
             wifi_match * 10 + food_match * 10 + power_rating * 4 - dist * 2)
    score = np.clip(score + np.random.normal(0, 3, n_samples), 0, 100)
    
    X = pd.DataFrame({
        'type_match': type_match,
        'budget_match': budget_match,
        'noise_match': noise_match,
        'wifi_match': wifi_match,
        'food_match': food_match,
        'dist': dist,
        'power_rating': power_rating
    })
    y = score
    
    model = RandomForestRegressor(n_estimators=100, max_depth=7, random_state=42)
    model.fit(X, y)
    
    with open(MODEL_PATH, "wb") as f:
        pickle.dump(model, f)
        
    print("Модель успешно обучена!")
    return model

ml_model = load_or_train_model()

@app.get("/")
def read_root():
    return {"status": "healthy", "service": "МЛ сервис: Места для учебы"}

@app.post("/predict")
def predict_places(request: RecommendationRequest):
    if not request.places:
        return {"user_id": request.user_id, "recommendations": []}
        
    recommendations = []
    feature_list = []
    
    for c in request.places:
        type_m = 1 if request.preferred_type in ["Any", "Любой", c.type] else 0
        budget_m = 1 if c.averageCheck <= request.max_budget else 0
        noise_m = 1 if request.preferred_noise_level in ["Any", "Любой", c.noiseLevel] else 0
        wifi_m = 1 if (not request.need_wifi) or c.hasWifi else 0
        food_m = 1 if (not request.need_food) or c.hasFood else 0
        dist = haversine_distance(request.user_lat, request.user_lon, c.latitude, c.longitude)
        
        feature_list.append({
            'type_match': type_m,
            'budget_match': budget_m,
            'noise_match': noise_m,
            'wifi_match': wifi_m,
            'food_match': food_m,
            'dist': dist,
            'power_rating': c.powerOutletsRating
        })
        
    X_pred = pd.DataFrame(feature_list)
    predictions = ml_model.predict(X_pred)
    
    for i, c in enumerate(request.places):
        pred_val = predictions[i]
        final_score = min(max(round(pred_val), 0), 100)
        
        reasoning_parts = []
        if feature_list[i]['type_match']: reasoning_parts.append("Идеальный тип места.")
        if feature_list[i]['budget_match']: reasoning_parts.append("Укладывается в бюджет.")
        if feature_list[i]['dist'] < 2.0: reasoning_parts.append("Близко к вам.")
            
        if final_score > 80:
            reasoning = "Отличный выбор! " + " ".join(reasoning_parts)
        elif final_score > 50:
            reasoning = "Хороший вариант. " + " ".join(reasoning_parts)
        else:
            reasoning = "Может не подойти по некоторым критериям."
            
        recommendations.append({
            "place_id": c.id,
            "score": final_score,
            "reasoning": reasoning,
            "distance_km": round(feature_list[i]['dist'], 2)
        })
    
    recommendations.sort(key=lambda x: x["score"], reverse=True)
    return {"user_id": request.user_id, "recommendations": recommendations}

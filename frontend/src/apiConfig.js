const API_BASE_URL = 'http://localhost:5100/api';
const ML_API_BASE_URL = 'http://localhost:8000';

export const ENDPOINTS = {
  AUTH: {
    LOGIN: `${API_BASE_URL}/auth/login`,
    REGISTER: `${API_BASE_URL}/auth/register`,
  },
  PLACE: {
    LIST: `${API_BASE_URL}/place/list`,
  },
  USER: {
    PROFILE: `${API_BASE_URL}/user/profile`,
  },
  FAVORITE: {
    GET: `${API_BASE_URL}/favorite`,
    TOGGLE: (id) => `${API_BASE_URL}/favorite/toggle/${id}`,
    COMPARE: `${API_BASE_URL}/favorite/compare`,
  },
  ML: {
    PREDICT: `${ML_API_BASE_URL}/predict`
  }
};

export default API_BASE_URL;

import axios from 'axios';

const api = axios.create({
    baseURL : "https://localhost:5500",
})

export default api;
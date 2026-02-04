import axios from "axios";

const api = axios.create({
  baseURL: "http://localhost:5089", // porta do seu backend
});

export default api;

// src/api/gameService.js
const API_URL = import.meta.env.VITE_API_URL; // from .env.local

export const createGame = async (playerNames) => {
  const response = await fetch(`${API_URL}/game`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(playerNames),
  });
  return await response.json();
};

export const getGame = async (gameId) => {
  const response = await fetch(`${API_URL}/game/${gameId}`);
  return await response.json();
};

export const rollBall = async (gameId, playerId, pins) => {
  const response = await fetch(`${API_URL}/game/${gameId}/roll`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ playerId, pins }),
  });
  return await response.json();
};

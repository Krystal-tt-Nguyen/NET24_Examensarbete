import { OpenAPI } from '../api/core/OpenAPI.ts'
import { useUserStore } from '../stores/user.ts';
import { BerryService } from '../api/index';
import { UserService } from '../api/index';

OpenAPI.BASE = import.meta.env.VITE_API_BASE_URL;

OpenAPI.TOKEN = async () => {
  const userStore = useUserStore();
  return userStore.token || ''; 
};

export const api = {
  Berry: BerryService,
  User: UserService
};


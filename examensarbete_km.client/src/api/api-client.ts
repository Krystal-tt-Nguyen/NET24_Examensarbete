// Importera baskonfigurationen och alla genererade tjänster
import { TestService } from './index';
import { UserService } from './index';

// 2. Skapa ett samlat objekt med alla services
export const api = {
  tests: TestService,
  User: UserService
};


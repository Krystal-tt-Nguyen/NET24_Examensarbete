// Importera baskonfigurationen och alla genererade tjänster
import { TestService } from './index';

// 2. Skapa ett samlat objekt med alla services
export const api = {
  tests: TestService,
};


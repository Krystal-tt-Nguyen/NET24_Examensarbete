// Importera baskonfigurationen och alla genererade tjänster
import { BerryService } from './index';
import { TestService } from './index';
import { UserService } from './index';

// 2. Skapa ett samlat objekt med alla services
export const api = {
  Berry: BerryService,
  tests: TestService,
  User: UserService
};


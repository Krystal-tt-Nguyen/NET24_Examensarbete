import 'dotenv/config'
import { execSync } from 'child_process'



const url = process.env.OPENAPI_URL



if (!url) {
  console.error('OPENAPI_URL saknas i .env')
  process.exit(1)
}



try {
  console.log(`Genererar kod från: ${url}...`);

  execSync(
    `npx openapi-typescript-codegen --input ${url} --output ./src/api`,
    {
      stdio: 'inherit',
      env: {
        ...process.env,
        NODE_TLS_REJECT_UNAUTHORIZED: '0' // Detta tvingar npx att ignorera SSL-fel
      }
    }
  )
} catch (error) {
  console.error('Kunde inte generera kod:', error.message);
  process.exit(1);
}

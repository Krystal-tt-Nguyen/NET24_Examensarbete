import 'dotenv/config'
import { execSync } from 'child_process'
import path from 'path'
import fs from 'fs'

const localFilePath = path.resolve('./Examensarbete_KM.Server_openapi.json');
const outputDir = path.resolve('./src/api'); // Tvinga absolut sökväg
const url = process.env.OPENAPI_URL;

const inputSource = fs.existsSync(localFilePath) ? localFilePath : url;

if (!inputSource) {
  console.error('Varken lokal OpenAPI-fil eller OPENAPI_URL hittades.');
  process.exit(1);
}

try {
  console.log(`--- CODEGEN START ---`);
  console.log(`Källa: ${inputSource}`);
  console.log(`Output: ${outputDir}`);

  // RENSA GAMLA FILER: Detta garanterar att vi ser om något går fel
  if (fs.existsSync(outputDir)) {
    console.log('Rensar gammal kod...');
    fs.rmSync(outputDir, { recursive: true, force: true });
  }

  execSync(
    `npx openapi-typescript-codegen --input "${inputSource}" --output "${outputDir}"`,
    {
      stdio: 'inherit',
      env: {
        ...process.env,
        NODE_TLS_REJECT_UNAUTHORIZED: '0'
      }
    }
  );

  console.log('--- CODEGEN KLAR: Services uppdaterade ---');
} catch (error) {
  console.error('Kunde inte generera kod:', error.message);
  process.exit(1);
}

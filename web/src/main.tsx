import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { App } from './App';
import { SessionProvider } from './auth/session';
import { Routeur } from './lib/routeur';
import './styles.css';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <Routeur>
      <SessionProvider>
        <App />
      </SessionProvider>
    </Routeur>
  </StrictMode>
);

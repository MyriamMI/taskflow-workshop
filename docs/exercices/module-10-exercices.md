# Module 10 : PWA et Deploiement - Feuillet d'exercices

## Preparation

```bash
git checkout starter/module-10
git checkout -b mon-travail/module-10
```

> **Point de depart** : L'application Blazor est complete avec API et authentification. On va la transformer en PWA installable et la containeriser avec Docker.

---

## Exercice 1 : Creer le manifest PWA

**Objectif** : Definir les metadonnees de l'application pour l'installation.

### Etape 1 : Creer `src/TaskFlow.Web/wwwroot/manifest.json`

```json
{
  "name": "TaskFlow Pro",
  "short_name": "TaskFlow",
  "description": "Application PWA collaborative de gestion de taches - Workshop IFAPME",
  "start_url": "/",
  "display": "standalone",
  "background_color": "#1e293b",
  "theme_color": "#3b82f6",
  "orientation": "any",
  "icons": [
    {
      "src": "icon-192.png",
      "sizes": "192x192",
      "type": "image/png"
    },
    {
      "src": "icon-512.png",
      "sizes": "512x512",
      "type": "image/png"
    }
  ],
  "categories": ["productivity", "utilities"]
}
```

> **Note** : Les fichiers `icon-192.png` et `icon-512.png` doivent exister dans `wwwroot/`. Vous pouvez utiliser n'importe quelle image PNG aux bonnes dimensions.

**Resultat attendu** : Le fichier JSON est valide et accessible via `/manifest.json`.

---

## Exercice 2 : Creer le Service Worker

**Objectif** : Permettre le fonctionnement hors-ligne avec une strategie Network First.

### Etape 1 : Creer `src/TaskFlow.Web/wwwroot/service-worker.js`

```javascript
const CACHE_NAME = 'taskflow-v1';

const RESOURCES_TO_CACHE = [
    '/',
    '/css/app.css',
    '/manifest.json'
];

// INSTALL : mise en cache des ressources statiques
self.addEventListener('install', event => {
    console.log('[ServiceWorker] Installation...');
    event.waitUntil(
        caches.open(CACHE_NAME).then(cache => {
            console.log('[ServiceWorker] Mise en cache des ressources');
            return cache.addAll(RESOURCES_TO_CACHE);
        })
    );
    self.skipWaiting();
});

// ACTIVATE : nettoyage des anciens caches
self.addEventListener('activate', event => {
    console.log('[ServiceWorker] Activation...');
    event.waitUntil(
        caches.keys().then(cacheNames => {
            return Promise.all(
                cacheNames
                    .filter(name => name !== CACHE_NAME)
                    .map(name => {
                        console.log('[ServiceWorker] Suppression ancien cache:', name);
                        return caches.delete(name);
                    })
            );
        })
    );
    self.clients.claim();
});

// FETCH : strategie Network First, Cache Fallback
self.addEventListener('fetch', event => {
    if (event.request.method !== 'GET') return;
    if (event.request.url.includes('/api/')) return;
    if (event.request.url.includes('/_blazor') ||
        event.request.url.includes('/_framework')) return;

    event.respondWith(
        fetch(event.request)
            .then(response => {
                if (response.ok) {
                    const responseClone = response.clone();
                    caches.open(CACHE_NAME).then(cache => {
                        cache.put(event.request, responseClone);
                    });
                }
                return response;
            })
            .catch(() => {
                return caches.match(event.request).then(cachedResponse => {
                    if (cachedResponse) return cachedResponse;
                    if (event.request.mode === 'navigate') {
                        return caches.match('/');
                    }
                    return new Response('Offline', { status: 503 });
                });
            })
    );
});
```

**Resultat attendu** : Le service worker intercepte les requetes et gere le cache.

---

## Exercice 3 : Ajouter les meta tags PWA dans App.razor

**Objectif** : Lier le manifest et enregistrer le service worker.

### Etape 1 : Modifier `src/TaskFlow.Web/App.razor`

Dans le `<head>`, ajouter :

```html
<!-- PWA -->
<meta name="description" content="TaskFlow Pro - Gestion de taches" />
<link rel="manifest" href="manifest.json" />
```

### Etape 2 : Avant la fermeture de `</body>`, ajouter le script d'enregistrement

```html
<script>
    if ('serviceWorker' in navigator) {
        navigator.serviceWorker.register('service-worker.js').catch(() => {});
    }
</script>
```

### Etape 3 : Tester l'installation PWA

```bash
dotnet run --project src/TaskFlow.Web/
```

1. Ouvrir dans Chrome/Edge
2. Une icone d'installation apparait dans la barre d'adresse
3. Cliquer pour installer l'application
4. Verifier : DevTools > Application > Service Workers (statut "activated")
5. Verifier : DevTools > Application > Manifest (les infos s'affichent)

**Resultat attendu** : L'application est installable comme une app native. Le service worker est actif.

---

## Exercice 4 : Creer le Dockerfile multi-stage

**Objectif** : Containeriser l'application pour le deploiement.

### Etape 1 : Creer `Dockerfile` a la racine du projet

```dockerfile
# Stage 1 : Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copier les fichiers de projet et restaurer
COPY TaskFlow.sln .
COPY src/TaskFlow.Domain/TaskFlow.Domain.csproj src/TaskFlow.Domain/
COPY src/TaskFlow.Services/TaskFlow.Services.csproj src/TaskFlow.Services/
COPY src/TaskFlow.Data/TaskFlow.Data.csproj src/TaskFlow.Data/
COPY src/TaskFlow.Web/TaskFlow.Web.csproj src/TaskFlow.Web/
COPY src/TaskFlow.API/TaskFlow.API.csproj src/TaskFlow.API/
COPY src/TaskFlow.Console/TaskFlow.Console.csproj src/TaskFlow.Console/

RUN dotnet restore

# Copier tout le code et publier
COPY . .
RUN dotnet publish src/TaskFlow.Web/TaskFlow.Web.csproj -c Release -o /app/publish

# Stage 2 : Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "TaskFlow.Web.dll"]
```

> **Pourquoi multi-stage ?** Le stage `build` utilise le SDK (lourd, ~700 Mo). Le stage `runtime` utilise uniquement le runtime ASP.NET (leger, ~100 Mo). L'image finale ne contient que le necessaire.

**Resultat attendu** : Le fichier `Dockerfile` est a la racine du projet, au meme niveau que `TaskFlow.sln`.

---

## Exercice 5 : Tester avec Docker

**Objectif** : Construire et executer l'image Docker.

### Etape 1 : Construire l'image

```bash
docker build -t taskflow-pro .
```

> La premiere construction peut prendre quelques minutes (telechargement des images .NET).

### Etape 2 : Lancer le conteneur

```bash
docker run -p 8080:8080 taskflow-pro
```

### Etape 3 : Tester

Naviguer vers : `http://localhost:8080`

### Etape 4 : Verifier la taille de l'image

```bash
docker images taskflow-pro
```

### Etape 5 : Arreter le conteneur

`Ctrl+C` dans le terminal, ou :

```bash
docker ps
docker stop <container-id>
```

**Resultat attendu** : L'application fonctionne dans Docker sur le port 8080. L'image fait environ 200-300 Mo (runtime ASP.NET + application publiee).

---

## Verification

Comparer votre travail avec la solution :

```bash
git diff module/10-deploiement -- src/TaskFlow.Web/wwwroot/ Dockerfile
```

Points cles a verifier :
- `manifest.json` avec nom, icones et display standalone
- `service-worker.js` avec strategie Network First
- `App.razor` reference le manifest et enregistre le service worker
- `Dockerfile` multi-stage (build + runtime)
- `docker build` et `docker run` fonctionnent

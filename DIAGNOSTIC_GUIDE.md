# Guide de Diagnostic - Images Vides

## ?? Problème : Les 5 dernières images apparaissent vides

### Outils de Diagnostic Ajoutés

J'ai ajouté 3 boutons de débogage pour vous aider à diagnostiquer le problème :

1. **?? Debug Images** - Affiche des informations détaillées dans la console
2. **? Force Load All** - Force le chargement de toutes les images
3. **?? Afficher en Taille Originale** - Le bouton existant (peut aussi aider au chargement)

---

## ?? Étapes de Diagnostic

### Étape 1 : Ouvrir la Console du Navigateur

1. Appuyez sur **F12** pour ouvrir les DevTools
2. Allez dans l'onglet **Console**
3. Rechargez la page

Vous verrez maintenant des logs détaillés :
```
?? Initializing Lazy Loading...
? Intersection Observer supported
??? Found 10 lazy images to observe
??? Observing image #1: https://...
??? Observing image #2: https://...
...
```

### Étape 2 : Cliquer sur "?? Debug Images"

Cliquez sur le bouton **"?? Debug Images"** dans la galerie.

La console affichera pour chaque image :
```
=== ?? IMAGE DEBUG INFO ===
Total images: 10

--- Image #1 ---
data-src: https://127.0.0.1:10000/devstoreaccount1/webappstoragedotnet-imagecontainer/image1.jpg
src: https://127.0.0.1:10000/devstoreaccount1/webappstoragedotnet-imagecontainer/image1.jpg
Classes: thumb loaded
Natural width: 800
Natural height: 600
Complete: true
```

**Cherchez les images avec** :
- `Natural width: 0` et `Natural height: 0` ? Image non chargée
- `?? Image not loaded or broken!` ? Problème de chargement
- `? Test load FAILED` ? L'URL est invalide ou inaccessible

### Étape 3 : Vérifier le Network Tab

1. Ouvrez l'onglet **Network** dans DevTools
2. Filtrez par **"Img"**
3. Rechargez la page
4. Scrollez pour charger toutes les images

**Cherchez** :
- Images avec status **404** (Not Found) ? L'image n'existe pas dans le blob storage
- Images avec status **403** (Forbidden) ? Problème de permissions
- Images avec status **Failed** ? Problème de connexion réseau

### Étape 4 : Cliquer sur "? Force Load All"

Ce bouton force le chargement immédiat de toutes les images lazy-loaded.

Observez la console :
```
? Force loading all images...
Loading #1: https://...
Loading #2: https://...
...
? Loaded 8/10
? Failed to load: https://... (images #9, #10)
```

Les échecs vous indiqueront quelles images ont un problème.

---

## ?? Causes Possibles et Solutions

### Problème 1 : Images Supprimées du Blob Storage

**Symptôme** :
- Les 5 dernières images montrent des placeholders vides
- Console affiche : `? Failed to load: https://...`
- Network tab affiche : Status **404**

**Solution** :
```
Les images ont été supprimées du blob storage mais les URLs sont toujours 
dans la base de données ou le cache.
```

**Action** :
1. Vérifiez dans le portail Azure si les blobs existent
2. Ou utilisez Azure Storage Explorer
3. Re-téléversez les images manquantes

### Problème 2 : Problème de CORS

**Symptôme** :
- Console affiche : `CORS error` ou `Access-Control-Allow-Origin`
- Network tab affiche : Status **(failed)**

**Solution** :
Les images proviennent d'un domaine différent et CORS n'est pas configuré.

**Action** :
1. Dans Azure Portal, allez dans votre Storage Account
2. Settings ? CORS
3. Ajoutez une règle :
   - Allowed origins: `*` (ou votre domaine spécifique)
   - Allowed methods: `GET`
   - Allowed headers: `*`
   - Max age: `3600`

### Problème 3 : Problème de SAS Token Expiré

**Symptôme** :
- Console affiche : `403 Forbidden`
- Les URLs contiennent `?sig=...` (SAS token)
- Images fonctionnaient avant mais plus maintenant

**Solution** :
Le SAS token a expiré.

**Action** :
1. Générez un nouveau SAS token
2. Mettez à jour la configuration dans `appsettings.json`
3. Ou configurez les blobs avec accès public

### Problème 4 : Lazy Loading Intersection Observer

**Symptôme** :
- Images en bas de page ne se chargent jamais
- Même en scrollant jusqu'en bas
- Console montre : `??? Observing image #X` mais pas de `?? Image entering viewport`

**Solution** :
Le lazy loading observe les images mais ne détecte pas qu'elles entrent dans le viewport.

**Action** :
1. Cliquez sur **"? Force Load All"** pour charger immédiatement
2. Ou modifiez le `rootMargin` dans le code :

```javascript
rootMargin: '500px',  // Au lieu de '200px'
```

### Problème 5 : Container CSS qui cache les images

**Symptôme** :
- Les images sont chargées (Network tab montre 200 OK)
- Mais elles n'apparaissent pas visuellement
- Console debug montre `naturalWidth > 0` mais images invisibles

**Solution** :
Problème CSS - les images sont masquées.

**Action** :
Inspectez l'élément (clic droit ? Inspect) et vérifiez :
- `display: none`
- `opacity: 0`
- `visibility: hidden`
- `z-index` négatif

---

## ?? Solutions Rapides

### Solution 1 : Désactiver Temporairement le Lazy Loading

Si vous voulez tester sans lazy loading :

1. Ouvrez `Index.cshtml`
2. Trouvez la ligne :
```html
<img class="thumb lazy-load" 
     data-src="@item"
```

3. Changez en :
```html
<img class="thumb" 
     src="@item"
```

4. Rechargez la page

Toutes les images devraient maintenant se charger immédiatement.

### Solution 2 : Vérifier les URLs Directement

1. Cliquez sur **"?? Debug Images"**
2. Copiez l'URL `data-src` de l'image problématique
3. Collez-la dans un nouvel onglet du navigateur
4. Si l'image s'affiche ? Le problème est dans le lazy loading
5. Si elle ne s'affiche pas ? Le problème est l'URL ou le blob storage

### Solution 3 : Vérifier Azurite

Si vous utilisez Azurite localement :

1. Vérifiez qu'Azurite est en cours d'exécution :
```bash
# Vérifiez les processus
tasklist | findstr azurite
```

2. Vérifiez que le port 10000 est accessible :
```bash
# Test de connexion
curl http://127.0.0.1:10000/devstoreaccount1/?comp=list
```

3. Redémarrez Azurite si nécessaire :
```bash
azurite --silent --location ./azurite-data --debug ./azurite-data/debug.log
```

---

## ?? Commandes de Diagnostic Avancées

### Dans la Console du Navigateur

```javascript
// Lister toutes les images et leur état
document.querySelectorAll('.thumb').forEach((img, i) => {
    console.log(`Image ${i+1}:`, {
        url: img.dataset.src || img.src,
        loaded: img.complete,
        width: img.naturalWidth,
        height: img.naturalHeight,
        classes: img.className
    });
});

// Tester le chargement d'une URL spécifique
var testUrl = 'https://127.0.0.1:10000/devstoreaccount1/...';
var img = new Image();
img.onload = () => console.log('? URL valide');
img.onerror = () => console.error('? URL invalide');
img.src = testUrl;

// Compter les images par état
var stats = {
    total: document.querySelectorAll('.thumb').length,
    loaded: document.querySelectorAll('.thumb.loaded').length,
    loading: document.querySelectorAll('.thumb.lazy-load').length,
    error: document.querySelectorAll('.thumb.error').length
};
console.table(stats);
```

---

## ?? Checklist de Vérification

Utilisez cette checklist pour diagnostiquer systématiquement :

- [ ] Les 5 images existent-elles dans le blob storage ?
- [ ] Azurite est-il en cours d'exécution ?
- [ ] La console affiche-t-elle des erreurs 404 ou 403 ?
- [ ] Le bouton "Force Load All" charge-t-il les images ?
- [ ] Les URLs sont-elles correctes dans "Debug Images" ?
- [ ] Le Network tab affiche-t-il des requêtes réussies (200 OK) ?
- [ ] Les images s'affichent-elles en ouvrant l'URL directement ?
- [ ] CORS est-il configuré correctement ?
- [ ] Y a-t-il des erreurs JavaScript dans la console ?
- [ ] Le CSS masque-t-il les images ?

---

## ?? Prochaines Étapes

Après avoir suivi ce guide :

1. **Si les images se chargent avec "Force Load All"** :
   - Le problème est le lazy loading
   - Augmentez le `rootMargin` ou désactivez temporairement

2. **Si les images ne se chargent jamais** :
   - Le problème est les URLs ou le blob storage
   - Vérifiez qu'Azurite tourne
   - Vérifiez que les blobs existent

3. **Si certaines images se chargent mais pas d'autres** :
   - Comparez les URLs dans "Debug Images"
   - Cherchez des différences dans les noms de fichiers
   - Vérifiez les permissions blob par blob

---

**Rapportez les résultats des tests** pour un diagnostic plus précis !

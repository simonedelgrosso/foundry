# Foundry — Roadmap

> **Stato:** bozza iniziale · **Aggiornata:** 2026-11-21
>
> La roadmap definisce l'ordine delle priorità, **non scadenze vincolanti**. Le funzionalità possono essere riviste dopo le prime prove d'uso.

## Visione

Foundry è un workspace personale per raccogliere idee e seguire progetti software dalla pianificazione alla manutenzione: attività, bug, progressi e decisioni tecniche.

### Problema da risolvere

Il prototipo attuale salva i dati nel browser e non sincronizza modifiche fra dispositivi. Foundry deve garantire **persistenza centralizzata**, accesso personale sicuro e una demo pubblica che non esponga né modifichi dati reali.

### Non-obiettivi iniziali

- SaaS multiutente, registrazione pubblica, ruoli complessi e fatturazione.
- Microservizi, Kubernetes o infrastruttura distribuita.
- Integrazione GitHub, automazioni e statistiche avanzate prima del completamento dell'MVP.
- Replica completa di Jira o di altri strumenti di project management.

## Fase 0 — Fondamenta tecniche

**Risultato atteso:** repository clonabile e applicazioni compilabili localmente.

- [ ] Solution `.slnx` con `Domain`, `Application`, `Infrastructure`, `Api`.
- [ ] Frontend Angular separato nella stessa repository.
- [ ] Progetti di test e primi test di esempio.
- [ ] Configurazione locale, `.gitignore`, README e documentazione iniziale.
- [ ] Build .NET e Angular completate senza errori.
- [ ] Primo commit pubblicato.

**Criterio di completamento:** da una clone pulita è possibile ripristinare dipendenze, compilare backend e frontend, eseguire i test e avviare l'API localmente seguendo il README.

## Fase 1 — MVP funzionale

**Risultato atteso:** usare Foundry quotidianamente per registrare e aggiornare progetti, attività e bug su un database persistente.

### Dominio e persistenza

- [ ] Definire entità e invarianti minime (`Project`, `ProjectTask`, `Issue` o equivalenti; evitare sovrapposizioni inutili).
- [ ] Integrare EF Core con SQL Server e creare la prima migration.
- [ ] Definire campi obbligatori, stati, priorità e relazioni essenziali.

### API

- [ ] CRUD dei progetti.
- [ ] Creazione, modifica, completamento ed elenco delle attività per progetto.
- [ ] Registrazione e gestione dei bug per progetto.
- [ ] Validazione input, codici HTTP appropriati, gestione errori e OpenAPI.

### Frontend

- [ ] Elenco progetti e dettaglio progetto.
- [ ] Interfacce per creare e modificare progetti, attività e bug.
- [ ] Filtri essenziali per stato e priorità.
- [ ] Layout utilizzabile su desktop e smartphone.
- [ ] Stati di caricamento, errore e assenza di dati.

### Sicurezza e accesso

- [ ] Definire e implementare autenticazione per il solo proprietario.
- [ ] Proteggere **lato server** tutti gli endpoint di scrittura e quelli che restituiscono dati privati.
- [ ] Definire una modalità demo con dataset fittizio separato e accesso esclusivamente in lettura.
- [ ] Verificare che la demo non permetta di leggere o modificare dati personali, nemmeno chiamando direttamente le API.

### Verifica

- [ ] Unit test sulle regole di dominio e sui casi d'uso principali.
- [ ] Test d'integrazione per endpoint principali e persistenza.
- [ ] Verifica manuale del flusso completo: crea progetto → aggiungi attività/bug → modifica stato → ricarica → ritrova dati.

**Criterio di completamento:** dopo il riavvio dell'applicazione, dati e modifiche rimangono disponibili; i flussi fondamentali funzionano e le autorizzazioni impediscono modifiche tramite la demo.

## Fase 2 — Migrazione e utilizzo reale

**Risultato atteso:** Foundry sostituisce il prototipo precedente per l'uso quotidiano.

- [ ] Verificare come esportare i dati attuali dal browser/prototipo.
- [ ] Definire un formato di importazione versionato (es. JSON) con validazione.
- [ ] Eseguire una migrazione di prova su dati copiati e confrontare conteggi e contenuti.
- [ ] Importare i dati reali preservando informazioni utili ed evitando duplicati.
- [ ] Documentare una procedura di backup e ripristino del database.
- [ ] Usare l'app su almeno due dispositivi e verificare la coerenza dei dati.

**Criterio di completamento:** i dati importati sono consultabili e modificabili in modo coerente da dispositivi diversi, e un backup può essere ripristinato con procedura documentata.

## Fase 3 — Deploy e portfolio

**Risultato atteso:** applicazione privata utilizzabile online e demo pubblica navigabile.

- [ ] Verificare quote e condizioni dei servizi Azure con sottoscrizione personale (senza crediti aziendali).
- [ ] Valutare Azure Container Apps per l'API e Azure SQL Database Free per la persistenza; confermare i costi prima dell'attivazione.
- [ ] Distribuire il client su GitHub Pages con routing SPA funzionante.
- [ ] Configurare HTTPS, CORS, secret e connection string in modo sicuro.
- [ ] Aggiungere pipeline GitHub Actions per build, test e deployment.
- [ ] Predisporre demo pubblica con dati fittizi e permessi di sola lettura.
- [ ] Pubblicare README completo, screenshot e una scheda di progetto nel portfolio.

**Criterio di completamento:** il proprietario accede online ai propri dati; un visitatore può navigare la demo senza registrarsi e senza poter modificare informazioni; build e deployment sono ripetibili.

## Fase 4 — Evoluzioni successive (backlog, non MVP)

- [ ] Roadmap grafiche e milestone.
- [ ] Registro delle decisioni architetturali per progetto.
- [ ] Dipendenze tra attività e priorità suggerite.
- [ ] Dashboard e metriche di avanzamento.
- [ ] Integrazione con repository e issue GitHub.
- [ ] Ricerca avanzata, tag, allegati e notifiche.
- [ ] Import/export manuale e automazioni aggiuntive.

## Decisioni aperte

| Tema | Ipotesi attuale | Da verificare |
| --- | --- | --- |
| Backend | ASP.NET Core Web API su .NET 10 | Nessuna modifica prevista nell'MVP |
| Frontend | Angular su GitHub Pages | Gestione route SPA e `baseHref` |
| Database | SQL Server + EF Core | Modello dati e opzione cloud gratuita effettiva |
| Hosting API | Azure Container Apps | Quote, scale-to-zero, costi accessori |
| Accesso | Singolo account personale + demo read-only | Implementazione dell'identità e separazione dei dataset |
| Migrazione | Import JSON | Esportabilità e formato dei dati del prototipo |

## Regola di priorità

Prima di aggiungere una feature, verificare se migliora almeno uno di questi risultati:

1. **Persistenza e affidabilità** dei dati.
2. **Utilizzo quotidiano** per progetti, attività e bug.
3. **Sicurezza** dell'account personale e della demo.
4. **Manutenibilità e verificabilità** del codice.

Le feature che non contribuiscono direttamente a questi obiettivi possono attendere una fase successiva.

# ADR-001 — Struttura della solution e della repository

- **Stato:** Accettata
- **Data:** 2026-11-21
- **Ambito:** Foundry — architettura del codice

## Contesto

Foundry nasce come evoluzione di un prototipo personale per organizzare lo sviluppo di progetti software: idee, progetti, attività, bug, roadmap e decisioni tecniche. Il prototipo conserva i dati nel browser; l'obiettivo è introdurre un backend e un database per accedere agli stessi dati da dispositivi diversi.

L'applicazione sarà usata principalmente dal proprietario, con una demo pubblica basata su dati fittizi e in sola lettura, senza registrazione di utenti esterni. Il codice dovrà essere comprensibile, testabile e presentabile nel portfolio, ma senza aggiungere complessità non giustificata dalle funzionalità.

## Decisione

Adottare un **monolite modulare** con separazione ispirata alla **Clean Architecture**. Organizzare i progetti .NET in una sola solution (`Foundry.slnx`) e conservare il client Angular nella stessa repository, ma fuori dalla solution .NET.

```text
foundry/
├── Foundry.slnx
├── src/
│   ├── Foundry.Domain/
│   ├── Foundry.Application/
│   ├── Foundry.Infrastructure/
│   ├── Foundry.Api/
│   └── Foundry.Client/          # Angular, fuori dalla solution .NET
├── tests/
│   ├── Foundry.Domain.Tests/
│   ├── Foundry.Application.Tests/
│   └── Foundry.IntegrationTests/
├── docs/
│   ├── decisions/
│   ├── development-log.md
│   └── roadmap.md
└── .github/workflows/
```

### Responsabilità

| Progetto | Responsabilità |
| --- | --- |
| `Foundry.Domain` | Entità, value object, regole e invarianti di dominio. Nessuna dipendenza dagli altri progetti Foundry. |
| `Foundry.Application` | Casi d'uso, contratti/porte e validazioni applicative; non dipende da database o HTTP. |
| `Foundry.Infrastructure` | Accesso ai dati, implementazioni di contratti applicativi e integrazioni esterne. |
| `Foundry.Api` | Endpoint HTTP, composizione delle dipendenze, configurazione, autenticazione e autorizzazione. |
| `Foundry.Client` | UI Angular, routing e comunicazione HTTP con l'API. |
| `tests/*` | Test unitari per dominio e applicazione, test d'integrazione per l'API e la persistenza. |

### Direzione dei riferimenti

```text
Domain          (nessun riferimento a progetti Foundry)
Application    -> Domain
Infrastructure -> Application, Domain
Api            -> Application, Infrastructure
Client  --HTTP--> Api
```

`Api` fa riferimento a `Infrastructure` **solo per la composizione delle dipendenze** e per il bootstrap. La logica di business deve restare indipendente dalla tecnologia di persistenza e dal trasporto HTTP.

### Convenzioni iniziali

- Organizzare i casi d'uso in `Application` **per funzionalità** (es. `Projects`, `Tasks`, `Issues`) anziché accumulare classi in cartelle generiche.
- Preferire controller ASP.NET Core per gli endpoint dell'MVP; la scelta non impedisce l'uso successivo di Minimal API.
- Introdurre interfacce quando definiscono confini reali o migliorano i test; evitare repository generici e astrazioni automatiche sopra EF Core.
- Introdurre librerie e pattern ulteriori (es. MediatR, CQRS esplicito) solo quando un caso d'uso li giustifica.
- Mantenere una sola API deployabile. Eventuali processi schedulati potranno essere aggiunti in seguito senza trasformare prematuramente Foundry in microservizi.

## Alternative considerate

| Alternativa | Motivo per cui non è stata scelta |
| --- | --- |
| Un unico progetto ASP.NET Core | Più semplice all'inizio, ma meno adatto all'obiettivo di esercitare confini architetturali e test isolati. |
| Microservizi | Complessità operativa, di rete e di deployment non giustificata da una piccola applicazione personale. |
| Un progetto per ogni feature | Aumenta il numero di assembly e la manutenzione prima di avere necessità concrete. |
| Angular in una repository separata | Possibile, ma un monorepo semplifica la gestione coordinata di API, client e documentazione nell'MVP. |
| Azure Functions come backend principale | Valida alternativa serverless, ma per API prevalentemente CRUD si preferisce una normale ASP.NET Core Web API. |

## Conseguenze

**Vantaggi**

- Dipendenze esplicite e testabilità dei casi d'uso.
- Possibilità di cambiare provider cloud o database con un impatto circoscritto.
- Una sola repository per codice, test, documentazione e pipeline.
- Struttura illustrabile nel portfolio.

**Costi e compromessi**

- Più progetti e configurazione iniziale rispetto a un'API monolitica con un solo `.csproj`.
- Rischio di introdurre livelli eccessivamente astratti: il numero di classi e interfacce deve restare proporzionato all'MVP.
- Clean Architecture non garantisce di per sé una buona progettazione: i confini vanno rispettati durante l'implementazione.

## Decisioni correlate ancora aperte

Questa ADR **non** approva automaticamente le seguenti scelte:

- **Persistenza:** SQL Server + EF Core è l'ipotesi preferita; edizione e configurazione da validare.
- **Hosting:** frontend su GitHub Pages; backend su Azure (Container Apps candidato), da verificare per costi e disponibilità del piano gratuito.
- **Database cloud:** Azure SQL Database Free è candidato, soggetto a verifica della sottoscrizione e delle quote.
- **Autenticazione:** accesso personale privato e demo in sola lettura; meccanismo tecnico da progettare.
- **Importazione dati:** formato e disponibilità dell'export dal prototipo da verificare.

Documentare queste decisioni in ADR separate quando saranno confermate.

## Criteri di revisione

Riconsiderare questa decisione se la struttura genera duplicazioni sistematiche, rallenta significativamente lo sviluppo oppure emergono requisiti (es. elaborazioni indipendenti, multiutenza) che rendono necessari confini diversi.

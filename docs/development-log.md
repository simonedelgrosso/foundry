# Foundry — Development Log

Diario delle **attività significative**, dei problemi incontrati e delle decisioni prese nello sviluppo di Foundry.

Questo file non sostituisce la cronologia Git: annotare qui soprattutto *perché* è stata fatta una scelta, cosa è stato verificato e cosa rimane da risolvere. Le decisioni architetturali durature vanno descritte in una [ADR](decisions/001-solution-structure.md).

## Stato attuale

- **Fase:** avvio del progetto / scaffolding
- **Obiettivo corrente:** creare solution, client, progetti di test e documentazione; verificare che build e test iniziali funzionino
- **Prossimo obiettivo:** definire l'MVP e modellare `Project` e le prime attività
- **Riferimento:** [Roadmap](roadmap.md)

## 2026-11-21 — Avvio e impostazione architetturale

### Contesto

Il prototipo precedente, denominato *Officina Progetti*, memorizza i dati nel browser. Questo impedisce di ritrovare automaticamente le modifiche passando da un dispositivo all'altro. La nuova applicazione si chiamerà **Foundry** e sarà utilizzata come strumento personale e come progetto da mostrare nel portfolio.

### Decisioni

- Monorepo con solution .NET e frontend Angular.
- Architettura a quattro progetti: `Domain`, `Application`, `Infrastructure`, `Api`.
- Separazione delle responsabilità e delle dipendenze secondo [ADR-001](decisions/001-solution-structure.md).
- Backend principale previsto come ASP.NET Core Web API, non Azure Functions.
- Demo pubblica in sola lettura, senza registrazione pubblica.

### Attività da verificare (non ancora segnate come concluse)

- [ ] Creare `Foundry.slnx` e i quattro progetti .NET.
- [ ] Creare il client Angular in `src/Foundry.Client`.
- [ ] Configurare i riferimenti tra progetti.
- [ ] Creare i progetti di test.
- [ ] Aggiungere `.gitignore`, `.editorconfig` e README.
- [ ] Eseguire build e test iniziali.
- [ ] Effettuare il primo commit e push sul repository GitHub.

### Questioni aperte

- Confermare hosting Azure e limiti di costo prima del deployment.
- Definire strategia di autenticazione per l'account personale e accesso demo.
- Verificare come esportare i dati dal prototipo originale.

### Prossimo passo

Completare lo scaffolding; poi definire un modello di dominio minimo e una prima feature verticale end-to-end.

---

## Template per le prossime sessioni

*Copia questa sezione sotto una nuova data; evita di annotare modifiche già evidenti dai commit.*

```markdown
## YYYY-MM-DD — Titolo della sessione

### Obiettivo

### Modifiche principali
- 

### Decisioni e motivazioni
- 

### Problemi incontrati / soluzioni
- 

### Verifiche effettuate
- [ ] Build
- [ ] Test
- [ ] Controllo manuale

### Questioni aperte
- 

### Prossimo passo
- 

### Riferimenti
- Commit / PR:
- ADR:
```

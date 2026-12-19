# CinemaApp — Kinoteatr Bilet Kassası Sistemi

.NET 10 platformasında N-Tier (3 qatlı) arxitektura ilə hazırlanmış Console tətbiqi.

## Arxitektura
- **CinemaApp.DAL**: Modellər (`Movie`, `Session`, `Ticket`), repository interfeysləri, `InMemory` və `File` (`Documents\CinemaApp\*.txt`) repository-ləri.
- **CinemaApp.BLL**: DTO-lar, `RepositoryFactory`, `StorageType` və bütün 16 biznes qaydasını (Q1–Q16) yoxlayan Service sinifləri.
- **CinemaApp.ConsoleUI**: Kassir interfeysi, 5×8 oturacaq xəritəsi, menyular və giriş formatı yoxlamaları.

## Necə işə salmaq olar
1. `sample-data` qovluğundakı `movies.txt`, `sessions.txt` və `tickets.txt` fayllarını `Documents\CinemaApp` qovluğuna kopyalayın (istəyə bağlı).
2. `CinemaApp.sln` faylını Visual Studio ilə açın və `CinemaApp.ConsoleUI` layihəsini işə salın (`F5`).
3. Yaddaş rejimini dəyişmək üçün `Program.cs` faylında `StorageType.File` və ya `StorageType.InMemory` seçin.

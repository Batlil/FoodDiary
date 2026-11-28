\## ЛР 8: запити LINQ та асинхронний доступ до даних



Перевірено відсутність синхронних викликів (`ToList(`, `First(`, `FirstOrDefault(`, `SaveChanges(`) та блокувань (`.Result`, `.Wait()`) у коді доступу до даних:

\- `Components/Pages/MealEntryPages/Index.razor` (`OnInitializedAsync`, `LoadAsync`, `ToListAsync`, `await using var db = await DbFactory.CreateDbContextAsync()`)

\- `Components/Pages/MealEntryPages/Create.razor` (`OnInitializedAsync`, `AddMealEntry`, `ToListAsync`, `SaveChangesAsync`)

\- `Components/Pages/MealEntryPages/Edit.razor` (`OnInitializedAsync`, `UpdateMealEntry`, `FirstOrDefaultAsync`, `ToListAsync`, `SaveChangesAsync`)


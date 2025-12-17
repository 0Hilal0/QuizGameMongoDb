Applikationen använder en connection string som hämtas från en miljövariabel med namnet `MONGODB_URI` i stället för att ligga i koden,

1. Öppna Startmenyn, skriv “miljövariabler” och välj  
   “Redigera systemmiljövariabler” → klicka på “Miljövariabler…”.  
2. Under “Användarvariabler” klicka på “Ny…”
   - Variabelnamn: `MONGODB_URI`  
   - Variabelvärde: din MongoDB connection string, t.ex.  
     `mongodb+srv://<user>:<password>@<cluster>.mongodb.net/?retryWrites=true&w=majority` 
3. Spara allt och starta om Visual Studio.

När programmet körs läses connection string från `Environment.GetEnvironmentVariable("MONGODB_URI")`, så varje person som kör projektet använder sin egen databas.

Kör projektet

1. Öppna lösningen i Visual Studio.  
2. Kontrollera att `MONGODB_URI` är satt.  
3. Tryck F5 eller klicka Start för att köra.

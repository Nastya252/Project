using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

string path = "data";
Directory.CreateDirectory(path);
string catalogPath = Path.Combine(path, "catalog.txt");
string ratingPath = Path.Combine(path, "rating.json");

Dictionary<string, string> catalog = LoadCatalog(catalogPath);
Dictionary<string, int> rating = LoadRating(ratingPath);
Console.WriteLine("Рекомендации фильмов по жанрам");


while (true){
    Console.WriteLine("1 - каталог  2 - оценить фильм  3 - мои оценки  4 - рекомендация  5 - добавить фильм  0 - выход");
    string choice = (Console.ReadLine() ?? "").Trim();
    Console.Write($">>> ");
    switch (choice){
        case "1": ShowCatalog(catalog); break;
        case "2": RatingFilm(catalog, rating, ratingPath); break;
        case "3": ShowMarks(rating); break;
        case "4": Recommend(catalog, rating); break;
        case "5": AddFilm(catalog, catalogPath); break;
        case "0": Console.WriteLine("Приятного просмотра!"); return;
        default: Console.WriteLine("[!!] Неизвестная команда."); break;
    }
}


Dictionary<string, string> LoadCatalog(string path){
    if (!File.Exists(path)) {
        string[] defaultFilms ={
            "1+1;драма;2011;8,9", "Аватар;фантастика;2009;8,0", "Гарри Поттер и философский камень;фэнтези;2001;8,3", "Интерстеллар;фантастика;2014;87",
            "Один дома;комедия;1990;8,3", "Атака титанов;аниме;2013;8,7", "Зелёная миля;драма;1999;9",
            "Пираты Карибского моря:Проклятие Черной жемчужины;фэнтези;2003;8,4", "Форрест Гамп;драма;1994;8,9",
            "Шрэк;мультфильм;2001;8,2", "Унесённые призраками;аниме;2001;8,6"
        };
        File.WriteAllLines(path, defaultFilms, Encoding.UTF8);
    }
    Dictionary<string, string> catalog = new Dictionary<string, string>();
    foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
    {
        string[] film = line.Split(';');
        if (film.Length == 4 && !catalog.ContainsKey(film[0])) { 
            catalog.Add(film[0], $"{film[1]};{film[2]};{film[3]}"); 
        }
    }
    return catalog;
}

void ShowCatalog(Dictionary<string, string> catalog){ 
    Console.WriteLine("КАТАЛОГ:");
    int i = 1;
    foreach (KeyValuePair<string, string> film in catalog){
        string[] movie = film.Value.Split(';');
        Console.WriteLine($"{i}. {film.Key} | Жанр: {movie[0]} | Год выпуска: {movie[1]} | Рейтинг: {movie[2]}");
        i++;
    }
}

int Number(string text, int min, int max){
    while (true){
        Console.Write(text);
        if (int.TryParse((Console.ReadLine() ?? "").Trim(), out int num) && num >= min && num <= max) {
            return num; 
        }
        Console.WriteLine($"[!!] Нужно целое число от {min} до {max}");
    }
}

void SaveRating(string path, Dictionary<string, int> rating){
    try {
        File.WriteAllText(path, JsonSerializer.Serialize(rating), Encoding.UTF8); 
    }
    catch (IOException) { 
        Console.WriteLine("[!!] Не удалось сохранить оценки"); 
    }
}

void RatingFilm(Dictionary<string, string> catalog, Dictionary<string, int> rating, string ratingPath){
    List<string> titles = new List<string>();
    foreach (string title in catalog.Keys) {
        titles.Add(title); 
    }
    Console.WriteLine("Какой фильм оцениваем?");
    for (int i = 0; i < titles.Count; i++) {
        string[] film = catalog[titles[i]].Split(';');
        string mark = rating.ContainsKey(titles[i]) ? $" (ваша оценка: {rating[titles[i]]})" : "";
        Console.WriteLine($"  {i + 1} - {titles[i]} ({film[0]}, {film[1]}){mark}");
    }
    int chosen = Number("Номер фильма (0 - отмена): ", 0, titles.Count);
    if (chosen == 0) { 
        Console.WriteLine("[-] Отмена"); 
        return; 
    }
    int score = Number("Оценка 1-10: ", 1, 10);
    rating[titles[chosen - 1]] = score;
    SaveRating(ratingPath, rating);
    Console.WriteLine($"[OK] «{titles[chosen - 1]}» - {score} из 10.");
}

void ShowMarks(Dictionary<string, int> rating)
{
    Console.WriteLine();
    if (rating.Count == 0) { 
        Console.WriteLine("Оценок пока нет - пункт 2"); 
        return; 
    }
    Console.WriteLine("Ваши оценки:");
    foreach (KeyValuePair<string, int> myMark in rating){
        Console.WriteLine($"  {myMark.Key} - {myMark.Value} / 10");
    }
}

Dictionary<string, int> LoadRating(string path){
    Dictionary<string, int> empty = new Dictionary<string, int>();
    if (!File.Exists(path)) { 
        return empty; 
    }
    try{
        return JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(path, Encoding.UTF8)) ?? empty;
    }
    catch (JsonException) { 
        Console.WriteLine("[!!] Файл оценок повреждён"); 
        return empty; 
    }
    catch (IOException) { 
        Console.WriteLine("[!!] Не удалось прочитать файл оценок"); 
        return empty; 
    }
}

void Recommend(Dictionary<string, string> catalog, Dictionary<string, int> rating){
    if (rating.Count == 0) {
        Console.WriteLine("[!!] Сначала поставьте хотя бы одну оценку (пункт 2)");
        return;
    }
    Dictionary<string, int> sum = new Dictionary<string, int>();
    Dictionary<string, int> count = new Dictionary<string, int>();
    foreach (KeyValuePair<string, int> myMark in rating){
        if (!catalog.ContainsKey(myMark.Key)) {
            continue;
        }
        string genre = catalog[myMark.Key].Split(';')[0];
        if (!sum.ContainsKey(genre)) {
            sum.Add(genre, 0);
            count.Add(genre, 0);
        }
        sum[genre] += myMark.Value;
        count[genre]++;
    }
    Dictionary<string, int> genreScores = new Dictionary<string, int>();
    Console.WriteLine("Ваш жанровый профиль:");
    foreach (KeyValuePair<string, int> genre in sum){
        double avg = (double)sum[genre.Key] / count[genre.Key];
        string score = avg >= 8 ? "очень нравится" : avg >= 6 ? "нравится" : avg >= 4 ? "нейтрально" : "не нравится";
        genreScores.Add(genre.Key, sum[genre.Key] - 5 * count[genre.Key]);
        Console.WriteLine($"  {genre.Key}: средняя оценка {avg:0.0} из 10 - {score} (оценок: {count[genre.Key]})");
    }
    List<string> titles = new List<string>();
    List<int> genrePoints = new List<int>();
    List<double> catalogScores = new List<double>();
    foreach (KeyValuePair<string, string> film in catalog){
        if (rating.ContainsKey(film.Key)) {
            continue;
        }
        string[] movie = film.Value.Split(';');
        int genrePoint = genreScores.ContainsKey(movie[0]) ? genreScores[movie[0]] : 0;
        titles.Add(film.Key);
        genrePoints.Add(genrePoint);
        catalogScores.Add(double.Parse(movie[2].Replace('.', ',')));
    }
    if (titles.Count == 0) {
        Console.WriteLine("Все фильмы каталога уже оценены.");
        return;
    }
    for (int i = 0; i < titles.Count - 1; i++){
        int max = i;
        for (int j = i + 1; j < titles.Count; j++){
            if (genrePoints[j] > genrePoints[max] || (genrePoints[j] == genrePoints[max] && catalogScores[j] > catalogScores[max])){
                max = j;
            }
        }
        if (max != i){
            string tt = titles[i]; titles[i] = titles[max]; titles[max] = tt;
            int tg = genrePoints[i]; genrePoints[i] = genrePoints[max]; genrePoints[max] = tg;
            double tc = catalogScores[i]; catalogScores[i] = catalogScores[max]; catalogScores[max] = tc;
        }
    }
    Console.WriteLine("РЕКОМЕНДАЦИИ:");
    int shown = titles.Count < 3 ? titles.Count : 3;
    for (int i = 0; i < shown; i++){
        string[] movie = catalog[titles[i]].Split(';');
        Console.WriteLine($"{i + 1}. {titles[i]} | {movie[0]} | {movie[1]} | рейтинг: {catalogScores[i]}");
    }
}

void AddFilm(Dictionary<string, string> catalog, string catalogPath){
    Console.Write("Название фильма: ");
    string title = (Console.ReadLine() ?? "").Trim();
    if (title == "") {
        Console.WriteLine("[!!] Название не может быть пустым");
        return;
    }
    if (catalog.ContainsKey(title)) {
        Console.WriteLine("[!!] Такой фильм уже есть в каталоге");
        return;
    }
    Console.Write("Жанр: ");
    string genre = (Console.ReadLine() ?? "").Trim();
    int year = Number("Год выпуска: ", 1895, 2100);
    double score = -1;
    while (score < 0 || score > 10){
        Console.Write("Рейтинг (0-10, можно дробный): ");
        string input = (Console.ReadLine() ?? "").Trim();
        if (double.TryParse(input, out score) && score >= 0 && score <= 10) {
            break;
        }
        Console.WriteLine("[!!] Нужно число от 0 до 10");
    }
    catalog.Add(title, $"{genre};{year};{score}");
    SaveCatalog(catalogPath, catalog);
    Console.WriteLine($"[OK] «{title}» добавлен в каталог.");
}

void SaveCatalog(string path, Dictionary<string, string> catalog){
    try {
        List<string> lines = new List<string>();
        foreach (KeyValuePair<string, string> film in catalog){
            lines.Add($"{film.Key};{film.Value}");
        }
        File.WriteAllLines(path, lines, Encoding.UTF8);
    }
    catch (IOException) {
        Console.WriteLine("[!!] Не удалось сохранить каталог");
    }
}

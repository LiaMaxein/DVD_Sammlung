using System;
using System.Collections.ObjectModel;
using System.Linq;
using DVD_Sammlung.Models;

namespace DVD_Sammlung.Repositories
{
    public interface IDVDRepository
    {
        ObservableCollection<DVD> GetAll();
        DVD GetById(int id);
        void Add(DVD dvd);
        void Update(DVD dvd);
        void Delete(int id);
        ObservableCollection<DVD> Search(string searchTerm);
    }

    public class DVDRepository : IDVDRepository
    {
        private readonly ObservableCollection<DVD> _dvds;
        private int _nextId = 1;

        public DVDRepository()
        {
            _dvds = new ObservableCollection<DVD>();
            InitializeBeispielDaten();
        }

        private void InitializeBeispielDaten()
        {
            // Herr der Ringe
            var lotr1 = new DVD
            {
                Id = _nextId++,
                Titel = "Der Herr der Ringe: Die Gefährten",
                Erscheinungsjahr = 2001,
                Genre = "Fantasy, Abenteuer",
                Produzenten = "Peter Jackson, Barrie M. Osborne, Fran Walsh",
                Bewertung = 5,
                IstFavorit = true,
                BildPfad = "/Images/der-herr-der-ringe-1.jpg"
            };
            lotr1.Schauspieler.Add(new Schauspieler { Id = 1, Name = "Elijah Wood", Rolle = "Frodo" });
            lotr1.Schauspieler.Add(new Schauspieler { Id = 2, Name = "Ian McKellen", Rolle = "Gandalf" });
            lotr1.Schauspieler.Add(new Schauspieler { Id = 3, Name = "Viggo Mortensen", Rolle = "Aragorn" });
            lotr1.Schauspieler.Add(new Schauspieler { Id = 4, Name = "Orlando Bloom", Rolle = "Legolas" });
            lotr1.Schauspieler.Add(new Schauspieler { Id = 5, Name = "Sean Astin", Rolle = "Sam" });
            lotr1.Schauspieler.Add(new Schauspieler { Id = 6, Name = "Cate Blanchett", Rolle = "Galadriel" });

            var lotr2 = new DVD
            {
                Id = _nextId++,
                Titel = "Der Herr der Ringe: Die zwei Türme",
                Erscheinungsjahr = 2002,
                Genre = "Fantasy, Abenteuer",
                Produzenten = "Peter Jackson, Barrie M. Osborne, Fran Walsh",
                Bewertung = 5,
                IstFavorit = true,
                BildPfad = "/Images/der-herr-der-ringe-2.jpg"
            };
            lotr2.Schauspieler.Add(new Schauspieler { Id = 7, Name = "Elijah Wood", Rolle = "Frodo" });
            lotr2.Schauspieler.Add(new Schauspieler { Id = 8, Name = "Ian McKellen", Rolle = "Gandalf" });
            lotr2.Schauspieler.Add(new Schauspieler { Id = 9, Name = "Viggo Mortensen", Rolle = "Aragorn" });

            var lotr3 = new DVD
            {
                Id = _nextId++,
                Titel = "Der Herr der Ringe: Die Rückkehr des Königs",
                Erscheinungsjahr = 2003,
                Genre = "Fantasy, Abenteuer",
                Produzenten = "Peter Jackson, Barrie M. Osborne, Fran Walsh",
                Bewertung = 5,
                IstFavorit = true,
                BildPfad = "/Images/der-herr-der-ringe-3.webp"
            };
            lotr3.Schauspieler.Add(new Schauspieler { Id = 10, Name = "Elijah Wood", Rolle = "Frodo" });
            lotr3.Schauspieler.Add(new Schauspieler { Id = 11, Name = "Ian McKellen", Rolle = "Gandalf" });
            lotr3.Schauspieler.Add(new Schauspieler { Id = 12, Name = "Viggo Mortensen", Rolle = "Aragorn" });

            // Der Hobbit
            var hobbit1 = new DVD
            {
                Id = _nextId++,
                Titel = "Der Hobbit: Eine unerwartete Reise",
                Erscheinungsjahr = 2012,
                Genre = "Fantasy, Abenteuer",
                Produzenten = "Peter Jackson, Fran Walsh, Carolynne Cunningham",
                Bewertung = 4,
                IstFavorit = true,
                BildPfad = "/Images/default.jpg"
            };
            hobbit1.Schauspieler.Add(new Schauspieler { Id = 13, Name = "Martin Freeman", Rolle = "Bilbo" });
            hobbit1.Schauspieler.Add(new Schauspieler { Id = 14, Name = "Ian McKellen", Rolle = "Gandalf" });
            hobbit1.Schauspieler.Add(new Schauspieler { Id = 15, Name = "Richard Armitage", Rolle = "Thorin" });
            hobbit1.Schauspieler.Add(new Schauspieler { Id = 16, Name = "Benedict Cumberbatch", Rolle = "Smaug" });

            var hobbit2 = new DVD
            {
                Id = _nextId++,
                Titel = "Der Hobbit: Smaugs Einöde",
                Erscheinungsjahr = 2013,
                Genre = "Fantasy, Abenteuer",
                Produzenten = "Peter Jackson, Fran Walsh, Carolynne Cunningham",
                Bewertung = 4,
                BildPfad = "/Images/default.jpg"
            };

            var hobbit3 = new DVD
            {
                Id = _nextId++,
                Titel = "Der Hobbit: Die Schlacht der Fünf Heere",
                Erscheinungsjahr = 2014,
                Genre = "Fantasy, Abenteuer",
                Produzenten = "Peter Jackson, Fran Walsh, Carolynne Cunningham",
                Bewertung = 4,
                BildPfad = "/Images/der-hobbit-die-schlacht-der-fuenf-heere-plakat.jpg"
            };

            // Die Avengers
            var avengers = new DVD
            {
                Id = _nextId++,
                Titel = "The Avengers",
                Erscheinungsjahr = 2012,
                Genre = "Action, Science-Fiction",
                Produzenten = "Kevin Feige",
                Bewertung = 5,
                IstFavorit = true,
                BildPfad = "/Images/avengers.jpeg"
            };
            avengers.Schauspieler.Add(new Schauspieler { Id = 17, Name = "Robert Downey Jr.", Rolle = "Iron Man" });
            avengers.Schauspieler.Add(new Schauspieler { Id = 18, Name = "Chris Evans", Rolle = "Captain America" });
            avengers.Schauspieler.Add(new Schauspieler { Id = 19, Name = "Scarlett Johansson", Rolle = "Black Widow" });
            avengers.Schauspieler.Add(new Schauspieler { Id = 20, Name = "Mark Ruffalo", Rolle = "Hulk" });
            avengers.Schauspieler.Add(new Schauspieler { Id = 21, Name = "Chris Hemsworth", Rolle = "Thor" });

            // Weitere Filme
            var stepmom = new DVD
            {
                Id = _nextId++,
                Titel = "Seite an Seite (Stepmom)",
                Erscheinungsjahr = 1998,
                Genre = "Drama, Familie",
                Produzenten = "Wendy Finerman",
                Bewertung = 3,
                BildPfad = "/Images/seite-an-seite.jpg"
            };
            stepmom.Schauspieler.Add(new Schauspieler { Id = 22, Name = "Julia Roberts", Rolle = "Isabel" });
            stepmom.Schauspieler.Add(new Schauspieler { Id = 23, Name = "Susan Sarandon", Rolle = "Jackie" });
            stepmom.Schauspieler.Add(new Schauspieler { Id = 24, Name = "Ed Harris", Rolle = "Luke" });

            var serendipity = new DVD
            {
                Id = _nextId++,
                Titel = "Liebe auf Umwegen (Serendipity)",
                Erscheinungsjahr = 2001,
                Genre = "Romantische Komödie",
                Produzenten = "Peter Chelsom, Simon Fields",
                Bewertung = 4,
                IstFavorit = true,
                BildPfad = "/Images/liebe-auf-umwegen.jpg"
            };
            serendipity.Schauspieler.Add(new Schauspieler { Id = 25, Name = "John Cusack", Rolle = "Jonathan" });
            serendipity.Schauspieler.Add(new Schauspieler { Id = 26, Name = "Kate Beckinsale", Rolle = "Sara" });

            var crazyStupidLove = new DVD
            {
                Id = _nextId++,
                Titel = "Crazy, Stupid, Love.",
                Erscheinungsjahr = 2011,
                Genre = "Romantische Komödie",
                Produzenten = "Denise Di Novi",
                Bewertung = 4,
                BildPfad = "/Images/crazy-stuoid.love.webp"
            };
            crazyStupidLove.Schauspieler.Add(new Schauspieler { Id = 27, Name = "Steve Carell", Rolle = "Cal" });
            crazyStupidLove.Schauspieler.Add(new Schauspieler { Id = 28, Name = "Ryan Gosling", Rolle = "Jacob" });
            crazyStupidLove.Schauspieler.Add(new Schauspieler { Id = 29, Name = "Emma Stone", Rolle = "Hannah" });
            crazyStupidLove.Schauspieler.Add(new Schauspieler { Id = 30, Name = "Julianne Moore", Rolle = "Emily" });

            var didYouHear = new DVD
            {
                Id = _nextId++,
                Titel = "Haben Sie das von den Morgans gehört?",
                Erscheinungsjahr = 2009,
                Genre = "Romantische Komödie",
                Produzenten = "Martin Shafer, Liz Glotzer",
                Bewertung = 3,
                BildPfad = "/Images/haben-sie-das-von-den-morgans-gehoert.webp"
            };
            didYouHear.Schauspieler.Add(new Schauspieler { Id = 31, Name = "Hugh Grant", Rolle = "Paul" });
            didYouHear.Schauspieler.Add(new Schauspieler { Id = 32, Name = "Sarah Jessica Parker", Rolle = "Meryl" });

            var babel = new DVD
            {
                Id = _nextId++,
                Titel = "Babel",
                Erscheinungsjahr = 2006,
                Genre = "Drama",
                Produzenten = "Alejandro González Iñárritu, Steve Golin",
                Bewertung = 4,
                BildPfad = "/Images/babel.webp"
            };
            babel.Schauspieler.Add(new Schauspieler { Id = 33, Name = "Brad Pitt", Rolle = "Richard" });
            babel.Schauspieler.Add(new Schauspieler { Id = 34, Name = "Cate Blanchett", Rolle = "Susan" });
            babel.Schauspieler.Add(new Schauspieler { Id = 35, Name = "Gael García Bernal", Rolle = "Santiago" });

            var legends = new DVD
            {
                Id = _nextId++,
                Titel = "Legenden der Leidenschaft",
                Erscheinungsjahr = 1994,
                Genre = "Drama, Romanze",
                Produzenten = "Edward Zwick, Marshall Herskovitz",
                Bewertung = 4,
                BildPfad = "/Images/legenden-der-leideschaft.webp"
            };
            legends.Schauspieler.Add(new Schauspieler { Id = 36, Name = "Brad Pitt", Rolle = "Tristan" });
            legends.Schauspieler.Add(new Schauspieler { Id = 37, Name = "Anthony Hopkins", Rolle = "Colonel Ludlow" });
            legends.Schauspieler.Add(new Schauspieler { Id = 38, Name = "Julia Ormond", Rolle = "Susannah" });

            var loveActually = new DVD
            {
                Id = _nextId++,
                Titel = "Love Actually",
                Erscheinungsjahr = 2003,
                Genre = "Romantische Komödie",
                Produzenten = "Tim Bevan, Eric Fellner, Duncan Kenworthy",
                Bewertung = 5,
                IstFavorit = true,
                BildPfad = "/Images/love-actually.jpg"
            };
            loveActually.Schauspieler.Add(new Schauspieler { Id = 39, Name = "Hugh Grant", Rolle = "Prime Minister" });
            loveActually.Schauspieler.Add(new Schauspieler { Id = 40, Name = "Emma Thompson", Rolle = "Karen" });
            loveActually.Schauspieler.Add(new Schauspieler { Id = 41, Name = "Keira Knightley", Rolle = "Juliet" });
            loveActually.Schauspieler.Add(new Schauspieler { Id = 42, Name = "Alan Rickman", Rolle = "Harry" });

            var bodyguard = new DVD
            {
                Id = _nextId++,
                Titel = "Bodyguard",
                Erscheinungsjahr = 1992,
                Genre = "Thriller, Romanze",
                Produzenten = "Lawrence Kasdan",
                Bewertung = 4,
                BildPfad = "/Images/bodyguard.webp"
            };
            bodyguard.Schauspieler.Add(new Schauspieler { Id = 43, Name = "Kevin Costner", Rolle = "Frank" });
            bodyguard.Schauspieler.Add(new Schauspieler { Id = 44, Name = "Whitney Houston", Rolle = "Rachel" });

            // Harry Potter Filme
            var hp1 = new DVD
            {
                Id = _nextId++,
                Titel = "Harry Potter und der Stein der Weisen",
                Erscheinungsjahr = 2001,
                Genre = "Fantasy, Abenteuer",
                Produzenten = "David Heyman",
                Bewertung = 5,
                IstFavorit = true,
                BildPfad = "/Images/harry-potter-und-der-stein-der-weisen.webp"
            };
            hp1.Schauspieler.Add(new Schauspieler { Id = 45, Name = "Daniel Radcliffe", Rolle = "Harry Potter" });
            hp1.Schauspieler.Add(new Schauspieler { Id = 46, Name = "Emma Watson", Rolle = "Hermione Granger" });
            hp1.Schauspieler.Add(new Schauspieler { Id = 47, Name = "Rupert Grint", Rolle = "Ron Weasley" });
            hp1.Schauspieler.Add(new Schauspieler { Id = 48, Name = "Alan Rickman", Rolle = "Snape" });
            hp1.Schauspieler.Add(new Schauspieler { Id = 49, Name = "Maggie Smith", Rolle = "McGonagall" });

            // Alle DVDs zur Collection hinzufügen
            _dvds.Add(lotr1);
            _dvds.Add(lotr2);
            _dvds.Add(lotr3);
            _dvds.Add(hobbit1);
            _dvds.Add(hobbit2);
            _dvds.Add(hobbit3);
            _dvds.Add(avengers);
            _dvds.Add(stepmom);
            _dvds.Add(serendipity);
            _dvds.Add(crazyStupidLove);
            _dvds.Add(didYouHear);
            _dvds.Add(babel);
            _dvds.Add(legends);
            _dvds.Add(loveActually);
            _dvds.Add(bodyguard);
            _dvds.Add(hp1);
        }

        public ObservableCollection<DVD> GetAll()
        {
            return _dvds;
        }

        public DVD GetById(int id)
        {
            return _dvds.FirstOrDefault(d => d.Id == id);
        }

        public void Add(DVD dvd)
        {
            dvd.Id = _nextId++;
            _dvds.Add(dvd);
        }

        public void Update(DVD dvd)
        {
            var existing = GetById(dvd.Id);
            if (existing != null)
            {
                var index = _dvds.IndexOf(existing);
                _dvds[index] = dvd;
            }
        }

        public void Delete(int id)
        {
            var dvd = GetById(id);
            if (dvd != null)
            {
                _dvds.Remove(dvd);
            }
        }

        public ObservableCollection<DVD> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return _dvds;

            var results = _dvds.Where(d => 
                d.Titel.ToLower().Contains(searchTerm.ToLower()) ||
                d.Genre.ToLower().Contains(searchTerm.ToLower()) ||
                d.Produzenten.ToLower().Contains(searchTerm.ToLower()) ||
                d.Schauspieler.Any(s => s.Name.ToLower().Contains(searchTerm.ToLower())))
                .ToList();

            return new ObservableCollection<DVD>(results);
        }
    }
}
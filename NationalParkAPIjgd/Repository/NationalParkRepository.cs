using NationalParkAPIjgd.Data;
using NationalParkAPIjgd.Models;
using NationalParkAPIjgd.Repository.IRepository;

namespace NationalParkAPIjgd.Repository
{
    public class NationalParkRepository : INationalParkRepository
    {
        private readonly ApplicationDbContext _context;

        public NationalParkRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool CreateNationalPark(NationalPark nationalPark)
        {
            _context.NationalParks.Add(nationalPark);
            return  Save();
        }

        public bool DeleteNationalPark(NationalPark nationalPark)
        {
            _context.NationalParks.Remove(nationalPark);
            return Save();
        }

        public NationalPark GetNationalPark(int nationalParkId) //find
        {
           return _context.NationalParks.Find(nationalParkId);
        }

        public ICollection<NationalPark> GetNationalParks() //display 
        {
            return _context.NationalParks.ToList();
        }

        public bool NationalParkExists(int nationalParkId)
        {
            return _context.NationalParks.Any(np => np.Id == nationalParkId);
        }

        public bool NationalParkExists(string nationalParkName)
        {
          return _context.NationalParks.Any(np=> np.Name == nationalParkName);
        }

        public bool Save()
        {
            return _context.SaveChanges() >= 0;
        }
        public bool UpdateNationalPark(NationalPark nationalPark)
        {
            _context.NationalParks.Update(nationalPark);
            return Save();
        }
    }
}

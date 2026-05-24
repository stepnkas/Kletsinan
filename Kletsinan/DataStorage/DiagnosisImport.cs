using Kletsinan.DataAccessLayer;
using Kletsinan.Domains;
using System.Text;

namespace Kletsinan.DataStorage
{
    public class DiagnosisImport
    {
        private readonly DbContextKletsinan _context;
        public DiagnosisImport(DbContextKletsinan context)
        {
            _context = context;
        }
        public void ImportFromCsv(string path)
        {
            if (_context.Diagnosis.Any())
                return; 

            var lines = File.ReadAllLines(path, Encoding.UTF8);

            foreach (var line in lines.Skip(1)) 
            {
                var values = ParseCsv(line);
                var diagnosis = new Diagnosis
                {
                    Code = values[1],
                    Name = values[2],
                    ParentCode = values[3] == "No" ? null : values[3],
                    Level = int.Parse(values[4])
                };
                _context.Diagnosis.Add(diagnosis);
            }
            _context.SaveChanges();
        }

        private List<string> ParseCsv(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            var current = "";

            foreach (var ch in line)
            {
                if (ch == '\"')
                    inQuotes = !inQuotes;
                else if (ch == ',' && !inQuotes)
                {
                    result.Add(current);
                    current = "";
                }
                else
                    current += ch;
            }
            result.Add(current);
            return result;
        }
    }
}

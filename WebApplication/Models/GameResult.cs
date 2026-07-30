using System.Data;

namespace WebApplication.Models
{
    public class GameResult
    {
        public int Id { get; set; } //변수같은 일종의 함수
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string Score{ get; set; }
        public DataSetDateTime Data { get; set; }
    }
}

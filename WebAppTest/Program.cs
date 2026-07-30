namespace WebAppTest
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //설정

            builder.Services.AddControllers().AddXmlSerializerFormatters();
            //내가 컨트롤러 사용하는데 Json이 아닌 XML형태로 사용하겠다. 선언

            var app = builder.Build();



            app.MapControllers();

            app.Run();

            //1. API (Application Programming Interface)
            //개념 : 프로그램과 프로그램이 서로 데이터를 주고받기 위해 정해둔 
            //"전체적인 규칙", "소통 창구"임
            //비유 : 식당의 메뉴판과 주문 시스템 전체
            //손님(클라)이 주방(서버)에 마음대로 들어와서 냉장고를 뒤지는게 아니라 메뉴판에있는거 달라고 하면 서버가 해당 주문서를 보고 알맞는 
            //요리를 내보내주는 약속(시스템)이라고 보면 된다.

            //2. EndPoint
            //개념 : API 시스템 중에서, 클라이언트가 특정 데이터를 원할 때  실제로 접속해야하는 구체적인 도착지(URL) 개념
            //비유 : 메뉴판에 적혀있는 개별 요리 번호 또는 이름
            //API가 전체적인 메뉴판이라면, Endpoint는 GET/Item Post/Id 처럼 하나를 찝어서 부를 수 있는 구체적인 주문
        }
    }
}

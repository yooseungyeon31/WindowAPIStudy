using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAppTest.Controllers
{
    [Route("api/[controller]")] //어트리뷰트 => 메타데이터를 기록 //주소줄역할
    //라우트는 우리가 접속할 수 있는 길을 알려주는 것. => EndPoint 
    //api는 붙여도 없어도 된다. 
    [ApiController] //<== MapController 를 찾아서 라우팅할 수 있음. 
    [Produces("application/xml")]
    public class TestController : ControllerBase
    {

        //http verbs => GET,POST,PUT/PATCH.DELETE


        [HttpGet]
        public List <string> GetString()
        {
            List<string> msg = new List<string>(); //배열 만들기
            msg.Add("Test1"); //배열에 갑 추가하기
            msg.Add("Test2");
            msg.Add("Test3");

            return msg; //Json 시리얼 라이즈 해서 보냄
        }
    }
}

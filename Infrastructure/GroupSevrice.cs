using Dapper;
using Domain;
using Npgsql;
public class GroupSevrice : IGroupService
{
    private string connString = "Host=localhost;Port=5432;Database=newlesson;Username=postgres;Password=1234";
    public void AddGroup(Group group)
    {
         using var conn = new NpgsqlConnection(connString);
         conn.Open();
         string query=$"insert into groups(name,peopleInGroup) values(@name,@InGroup)";
         var cmd = conn.Execute(query, new {name=group.Name,InGroup=group.PeopleInGroup});
        // using  var cmd = new NpgsqlCommand(query ,conn);
        //  cmd.ExecuteNonQuery();
    }
    public void GetGroups()
    {
         using var conn = new NpgsqlConnection(connString);
         string query="select * from groups";
         var group = conn.Query<Group>(query);
         foreach (var item in group)
        {
            Console.WriteLine(item.Id + " " + item.Name + " " + item.PeopleInGroup);
        }
        //    using var cmd = new NpgsqlCommand(query,conn);
        //     var result = cmd.ExecuteReader();
        //     while (result.Read())
        //     {
        //            Console.WriteLine($"{result["id"]}-----{result["name"]}---{result["peopleInGruop"]}");
        //     }
    }
    public string Update(int groupId, int people)
    {
       using var conn = new NpgsqlConnection(connString);
       string query = $"update groups set peopleInGroup=@People where id=@GroupId"; 
         var result = conn.Execute(query, new{People=people,GroupId=groupId});
        // var result = cmd.ExecuteNonQuery();
        return result == 0? "Can not update group" : "group updated successfully";
    }
    public string Delete(int groupId)
    {
      using  var conn = new NpgsqlConnection(connString); 
      string query = $"delete from groups where id=@GroupId";
      var result = conn.Execute(query,new {GroupId=groupId});
    //   var cmd = new NpgsqlCommand(query,conn);
    //    var result = cmd.ExecuteNonQuery();
       return result==0? "Can not delete group": "Deleted successfully!";
    }
  
}


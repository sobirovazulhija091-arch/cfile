using Domain;

public interface IGroupService
{
public void AddGroup(Group group);
public void GetGroups();
public string Update(int groupId, int newStudentId);
public string Delete(int groupId);
}
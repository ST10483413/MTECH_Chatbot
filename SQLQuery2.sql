--creating a database called prog_tasks-- 
create database Progtask;

--use the prog_tasks database--
use Progtask;

   --creating a table [entity]
   --columns are task_id, task_name, task_description, task_dueDate, task_status
   -- List of columns 
   --task_id datatype int, and auto-increment 
   --task_name datatype varchar(put the number of letters)
   --task_description datatype varchar()
   --task_dueDate datatype varchar()
   --task_status datatype varchar()
   --create the table as tasks when doing the POE

   create table final_tasks(
   task_id int primary key identity(1,1),
  task_name varchar(100),
  task_description varchar(100),
  task_dueDate varchar(20),
  task_status varchar(20)
   );


   --select all from table demo_tasks
  select * from final_tasks


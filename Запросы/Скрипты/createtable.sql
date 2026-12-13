create table roles (
	roles_id integer generated always as identity primary key,
	roles_name varchar(20) unique not null
)

create table classes (
	classes_id integer generated always as identity primary key,
	classes_name varchar(30) unique not null
)

create table subjects (
	subjects_id integer generated always as identity primary key,
	subjects_title varchar(100) unique not null
)

create table teachers (
	teachers_id integer generated always as identity primary key,
	teachers_lastname varchar(70) not null,
	teachers_firstname varchar(70) not null, 
	teachers_login varchar(70) not null unique,
	teachers_password varchar(100) not null,
	roles_id int references roles(roles_id) not null
)

create table students (
	students_id integer generated always as identity primary key,
	students_lastname varchar(100) not null,
	students_firstname varchar(100) not null,
	classes_id int references classes(classes_id) not null 
)

create table lessons (
	lessons_id integer generated always as identity primary key,
	subjects_id int references subjects(subjects_id) not null,
	teachers_id int references teachers(teachers_id) not null,
	classes_id int references classes(classes_id) not null,
	lessons_date date not null,
	lessons_start_time time not null
)

create table posechenie (
	posechenie_id integer generated always as identity primary key,
	lessons_id int references lessons(lessons_id) on delete cascade not null,
	students_id int references students(students_id) on delete cascade not null,
	status varchar(1) check(status in ('+', 'Н', 'О', 'Б', 'У')) not null,
	unique(lessons_id, students_id)
)

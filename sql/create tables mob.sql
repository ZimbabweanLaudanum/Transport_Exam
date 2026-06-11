drop table automob.dbo.transportations;
drop table automob.dbo.statuses;
drop table automob.dbo.repairs;
drop table automob.dbo.cars;
drop table automob.dbo.drivers;

create table automob.dbo.drivers(
    driver_id int IDENTITY(1, 1) PRIMARY KEY,
    driver_name NVARCHAR(100)
)

create table automob.dbo.cars(
    car_id int IDENTITY(1, 1) PRIMARY KEY,
    car_name NVARCHAR(100),
    car_driver int,
    FOREIGN KEY (car_driver) REFERENCES drivers(driver_id),
    car_weight_limit int
)

create table automob.dbo.repairs(
    repair_id int IDENTITY(1, 1) PRIMARY KEY,
    car_id int,
    foreign key (car_id) REFERENCES cars(car_id),
    repair_date DATETIME,
    repair_cost decimal
)

create table automob.dbo.statuses(
    status_id int IDENTITY(1, 1) PRIMARY KEY,
    status_name nvarchar(20)
)

create table automob.dbo.transportations(
    transport_id int IDENTITY(1, 1) PRIMARY KEY,
    car_id int,
    foreign key (car_id) REFERENCES cars(car_id),
    driver_id int,
    foreign key (driver_id) REFERENCES drivers(driver_id),
    transport_date DATETIME,
    transport_cost DECIMAL,
    transport_status int,
    foreign key (transport_status) REFERENCES statuses(status_id) 
)
-- select * from automob.dbo.transportations;
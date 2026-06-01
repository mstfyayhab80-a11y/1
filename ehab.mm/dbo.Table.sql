CREATE TABLE [dbo].[student_Table]
(
	[studentid] INT NOT NULL PRIMARY KEY IDENTITY, 
    [studentname] NCHAR(10) NULL, 
    [agg] INT NULL, 
    [hawei] INT NULL, 
    [makaknozoh] NVARCHAR(MAX) NULL, 
    [address_id] INT NULL, 
    [major_id] INT NULL, 
    CONSTRAINT [FK_student_Table_ToTable] FOREIGN KEY ([Column]) REFERENCES [ToTable]([ToTableColumn])
)

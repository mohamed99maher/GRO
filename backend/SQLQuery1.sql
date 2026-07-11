-- 1. تنظيف جدول الأقسام عشان لو نزل منه حاجة مانكررهاش
DELETE FROM [Categories];

-- 2. إعادة إضافة الأقسام (Categories)
INSERT INTO [Categories] ([Name], [Description], [CreatedAt], [UpdatedAt])
VALUES 
(N'Software Development', N'Learn programming, web development, and software engineering.', GETUTCDATE(), NULL),
(N'Artificial Intelligence', N'Explore Machine Learning, Deep Learning, and NLP.', GETUTCDATE(), NULL),
(N'Design & Creative', N'UI/UX Design, Graphic Design, and Motion Graphics.', GETUTCDATE(), NULL);

-- 3. إضافة المدرسين مع عمود الـ FullName والـ CreatedAt الإجباريين
INSERT INTO [AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled], [AccessFailedCount], [FullName], [CreatedAt])
VALUES 
('inst-001', 'ahmed_ali', 'AHMED_ALI', 'ahmed@platform.com', 'AHMED@PLATFORM.COM', 1, 0, 0, 1, 0, N'Ahmed Ali', GETUTCDATE()),
('inst-002', 'sara_nour', 'SARA_NOUR', 'sara@platform.com', 'SARA@PLATFORM.COM', 1, 0, 0, 1, 0, N'Sara Nour', GETUTCDATE()),
('inst-003', 'omar_hassan', 'OMAR_HASSAN', 'omar@platform.com', 'OMAR@PLATFORM.COM', 1, 0, 0, 1, 0, N'Omar Hassan', GETUTCDATE());

-- 4. جلب الـ IDs بتاعة الأقسام
DECLARE @Cat1 INT, @Cat2 INT, @Cat3 INT;
SELECT @Cat1 = Id FROM [Categories] WHERE [Name] = N'Software Development';
SELECT @Cat2 = Id FROM [Categories] WHERE [Name] = N'Artificial Intelligence';
SELECT @Cat3 = Id FROM [Categories] WHERE [Name] = N'Design & Creative';

-- 5. إضافة 20 كورس (Courses)
INSERT INTO [Courses] ([Title], [Price], [InstructorId], [CategoryId], [CreatedAt], [UpdatedAt])
VALUES 
-- كورسات البرمجة (Category 1) - المدرس أحمد (inst-001)
(N'C# Zero to Hero', 49.99, 'inst-001', @Cat1, GETUTCDATE(), NULL),
(N'Mastering ASP.NET Core Web API', 79.99, 'inst-001', @Cat1, GETUTCDATE(), NULL),
(N'Entity Framework Core Advanced', 59.99, 'inst-001', @Cat1, GETUTCDATE(), NULL),
(N'Clean Architecture in .NET', 99.99, 'inst-001', @Cat1, GETUTCDATE(), NULL),
(N'Angular Full Course', 39.99, 'inst-001', @Cat1, GETUTCDATE(), NULL),
(N'React.js with Redux Toolkit', 45.00, 'inst-001', @Cat1, GETUTCDATE(), NULL),
(N'Data Structures & Algorithms', 29.99, 'inst-001', @Cat1, GETUTCDATE(), NULL),

-- كورسات الذكاء الاصطناعي (Category 2) - المدرسة سارة (inst-002)
(N'Python for Data Science', 34.99, 'inst-002', @Cat2, GETUTCDATE(), NULL),
(N'Machine Learning Basics', 69.99, 'inst-002', @Cat2, GETUTCDATE(), NULL),
(N'Deep Learning with PyTorch', 119.99, 'inst-002', @Cat2, GETUTCDATE(), NULL),
(N'Natural Language Processing (NLP)', 89.99, 'inst-002', @Cat2, GETUTCDATE(), NULL),
(N'Computer Vision Essentials', 75.50, 'inst-002', @Cat2, GETUTCDATE(), NULL),
(N'AI Ethics and Safety', 0.00, 'inst-002', @Cat2, GETUTCDATE(), NULL),
(N'Generative AI & LLMs', 149.99, 'inst-002', @Cat2, GETUTCDATE(), NULL),

-- كورسات التصميم (Category 3) - المدرس عمر (inst-003)
(N'UI/UX Design Principles', 55.00, 'inst-003', @Cat3, GETUTCDATE(), NULL),
(N'Figma Masterclass 2026', 40.00, 'inst-003', @Cat3, GETUTCDATE(), NULL),
(N'Adobe Photoshop for Beginners', 19.99, 'inst-003', @Cat3, GETUTCDATE(), NULL),
(N'Adobe Illustrator Advanced', 49.99, 'inst-003', @Cat3, GETUTCDATE(), NULL),
(N'Motion Graphics with After Effects', 85.00, 'inst-003', @Cat3, GETUTCDATE(), NULL),
(N'Mobile App Design Patterns', 60.00, 'inst-003', @Cat3, GETUTCDATE(), NULL);
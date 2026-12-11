DVLD – Driving & Vehicle License Department

نظام إدارة تراخيص القيادة والمركبات

📌 نظرة عامة على المشروع

مشروع DVLD هو نظام متكامل لإدارة خدمات تراخيص القيادة والمركبات، تم تطويره كجزء من Course 19 – Full Real Project تحت إشراف الدكتور محمد أبو هدهود (Dr. Mohammed Abu-Hadhoud) على منصة Programming Advices.

يهدف المشروع إلى إنشاء نظام متكامل لإدارة الأشخاص والمستخدمين والسائقين وطلبات إصدار وتجديد الرخص والاختبارات المختلفة، باستخدام تطبيق مكتبي مبني بلغة C# وقاعدة بيانات SQL Server.

🛠️ التقنيات المستخدمة

- C#
- Windows Forms
- .NET Framework
- SQL Server
- ADO.NET
- 3-Tier Architecture
- Object-Oriented Programming (OOP)

🏗️ الهيكل المعماري (3-Tier Architecture)

يعتمد المشروع على معمارية الطبقات الثلاث، بهدف تنظيم الكود وفصل المسؤوليات:

- Presentation Layer: مسؤولة عن واجهات المستخدم والتفاعل مع النظام.
- Business Layer: مسؤولة عن منطق العمل وقواعد التطبيق.
- Data Access Layer: مسؤولة عن الاتصال بقاعدة البيانات وتنفيذ عمليات البيانات.

✨ أهم مميزات المشروع

🔐 تسجيل الدخول وإدارة المستخدمين

- Login System.
- Start Screen.
- إدارة المستخدمين.
- إدارة صلاحيات المستخدمين.

👥 إدارة الأشخاص (People Management)

- إضافة أشخاص جدد.
- تعديل بيانات الأشخاص.
- حذف الأشخاص.
- البحث عن الأشخاص.
- عرض وإدارة بيانات الأشخاص.

👨‍💻 إدارة المستخدمين (Users Management)

- إضافة مستخدم جديد.
- تعديل بيانات المستخدمين.
- إدارة حسابات المستخدمين.
- إدارة صلاحيات الوصول.

🚗 طلبات رخص القيادة (Driving License Applications)

- طلبات إصدار الرخص المحلية.
- طلبات إصدار الرخص الدولية.
- جدولة اختبارات القيادة.
- اختبار النظر (Vision Test).
- الاختبار النظري (Written Test).
- الاختبار العملي (Street Test).

🪪 إدارة الرخص (License Management)

- إصدار رخص القيادة.
- تجديد الرخص.
- إصدار بدل فاقد أو تالف.
- حجز الرخص.
- فك حجز الرخص.
- سجل تاريخ الرخص.

📊 أقسام إضافية

- إدارة السائقين.
- إدارة أنواع الطلبات.
- إدارة أنواع الاختبارات.
- متابعة الطلبات والعمليات.

🗄️ قاعدة البيانات (Database)

يستخدم المشروع Microsoft SQL Server لإدارة وتخزين البيانات.

يتضمن المستودع نسخة احتياطية (Database Backup) لتسهيل استعادة قاعدة البيانات وتجهيز المشروع للتشغيل.

📂 هيكل المشروع (Project Structure)

DVLD-Project/
│
├── 3-Tier Architecture DVLD/
│
├── Database/
│   └── Database Backup
│
├── DVLD Project Form/
│   ├── Applications/
│   ├── Class Global/
│   ├── Driver/
│   ├── Login Screen/
│   ├── People/
│   ├── Properties/
│   ├── Record List/
│   ├── Start Screen/
│   ├── User/
│   ├── DVLD Project.csproj
│   ├── DVLD Project.sln
│   └── Program.cs
│
├── .gitignore
└── README.md

🚀 خطوات تشغيل المشروع

1. تحميل المشروع أو عمل Clone للمستودع.
2. استعادة قاعدة البيانات باستخدام ملف النسخة الاحتياطية.
3. إعداد Connection String بما يتناسب مع SQL Server على جهازك.
4. فتح ملف "DVLD Project.sln" باستخدام Visual Studio.
5. التأكد من تثبيت المتطلبات اللازمة.
6. عمل Build للمشروع وتشغيل التطبيق.

🔒 الخصوصية والبيانات

تم تجهيز ملفات المشروع للنشر مع مراعاة عدم مشاركة البيانات الشخصية أو الصور الشخصية للمستخدمين.

يُنصح باستخدام بيانات تجريبية عند تشغيل المشروع.

🙏 الشكر والتقدير

خالص الشكر والتقدير للدكتور محمد أبو هدهود على مجهوده الكبير، وشرحه المتميز، وما قدمه من علم وخبرة خلال Course 19، وعلى إتاحة الفرصة لتطبيق المفاهيم البرمجية من خلال بناء مشروع عملي متكامل.

📚 Course Information

Course: Course 19 – Full Real Project (DVLD)

Instructor: Dr. Mohammed Abu-Hadhoud

Platform: Programming Advices

---

Built with C# & SQL Server

From Learning Programming Concepts to Building Real-World Applications. 🚀
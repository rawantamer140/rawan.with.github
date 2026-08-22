namespace rawan.with.github
{
          #region namespace 
    //    /// <summary>
    //    /// Part 01 — Theoretical Questions
    ////​Q1 Object Copying
    ////​a) What happens when you assign one object variable to another object variable?
    ////When you assign one object variable to another, only the reference(memory address) is copied, not the actual object in heap memory.
    ////​b) Does assigning one object to another create a new object? Explain.
    ////No, it does not create a new object. Both variables will point to the exact same object instance on the heap, so modifying one affects the other.
    ////​c) What is the difference between copying an object and copying its reference?
    ////Copying a reference creates a second variable pointing to the same object in memory.Copying an object creates a brand new object instance with copied data.
    ////​Q2 Shallow Copy vs Deep Copy
    ////​a) What is a Shallow Copy?
    ////A shallow copy creates a new object instance, but copies references for any reference-type fields without duplicating the referenced objects.
    ////​b) What is a Deep Copy?
    ////A deep copy creates a new object instance and recursively duplicates all referenced objects, ensuring total independence between original and copied objects.
    ////​c) What happens to reference-type members when a Shallow Copy is created?
    ////Their reference addresses are copied, meaning both the original and copied objects share and point to the same referenced sub-objects.
    ////​d) What happens to reference-type members when a Deep Copy is created?
    ////New instances of the referenced sub - objects are created with cloned values, ensuring no shared memory locations between original and copy.
    ////​e) Give one situation where Deep Copy would be safer than Shallow Copy.
    ////When an object contains nested reference-type properties (like a shipment containing a destination address) and modifying the copy's address must not alter the original shipment's address.
    ////​Q3 Static Members
    ////​a) What is a static field, and how is it different from an instance field?
    ////A static field belongs to the class itself and is shared across all instances.An instance field belongs to a specific object instance, maintaining unique values per object.
    ////​b) What is a static method? Can a static method directly access instance members?
    ////A static method belongs to the class and can be invoked without creating an instance.No, it cannot directly access instance members because it operates without an instance context(this).
    ////​c) What is a static constructor, and when is it executed?
    ////A static constructor initializes static data or performs actions required once per class type. It executes automatically before the first instance is created or any static members are referenced.
    ////​d) What is a static class? Can you create an object from a static class?
    ////A static class is a class marked with static that can only contain static members and cannot be instantiated.No, you cannot create an object using the new keyword from a static class.
    ////​Q4 Extension Methods
    ////​a) What is an Extension Method?
    ////An extension method is a static method that enables you to add new methods to existing types without modifying the original code or deriving a new class.
    ////​b) What keyword must be used in the first parameter of an extension method?
    ////The this keyword.
    ////​c) Where must an extension method be declared?
    ////Inside a non-nested, non-generic static class.
    ////​d) Can an extension method access private members of the class it extends?
    ////No, extension methods can only access public (or accessible internal) members of the extended class.
    ////​Q5 Partial Classes and Partial Methods
    ////​a) What is a Partial Class?
    ////A partial class allows the definition of a single class, interface, or struct to be split across multiple.cs source files within the same assembly.
    ////​b) Why would a developer split one class into multiple files?
    ////To allow multiple developers to work on different parts of a large class simultaneously, or to separate auto-generated code from custom code.
    ////​c) What is a Partial Method?
    ////A partial method is a method declared in one part of a partial class whose implementation can optionally be provided in another part of the partial class.
    ////​d) What happens if a declared partial method has no implementation?
    ////The C# compiler removes the method signature and all calls to that method during compilation, resulting in zero runtime performance overhead.
    ////​Part
    //    /// </summary>


    //    public class _deliveryaddress()  //  ده عنوان التوصيل بدل ما اروح اكتبه جوه كل عربيه لا انا بعمل له كلاس منفصل احسن وخلاص 
    //    {   //--->  the name of vlass --> only contain lowr case acsi

    //        // هبدا جواه اكتب ال fieldes الي محتاجاها جوه عنوان التوصيل 
    //        // -->  fieldes wi;; be like --> street , city , country 

    //        public string? street { get; set; }

    //        public string? city { get; set; } // use --> nullable 

    //        public string? country { get; set; }


    //    }



    //    public abstract partial class _shipment
    //    {
    //        private string trackingstatus = "Pending";

    //        public string getTrackingStatus()
    //        {
    //            return trackingstatus;
    //        }

    //        public void UpdateTrackingStatus(string newStatus)
    //        {
    //            trackingstatus = newStatus;
    //            OnTrackingStatusChanged(newStatus);
    //        }

    //        partial void OnTrackingStatusChanged(string newStatus)
    //        {
    //            Console.WriteLine($"Tracking status changed to: {newStatus}");
    //        }
    //    }

    //    public abstract partial class _shipment()   // abstract ----------------> class 

    //    // it is will be like a parent for all --> track that i will put them later 
    //    {                  //  abstract --> act like --> versual --> that i will override on it latter --> with the all tracks that i will --> define it latter 
    //        // هنعتبر الشيبمسنت قالب قاعده مشترك لكل انواع العربيات التلاته الجايه 

    //        public string? trackingcode { get; set; }

    //        public string? description { get; set; }

    //        public decimal? weight { get; set; }

    //        public decimal? deliveryfee { get; set; }  //----->   رسوم التوصيل         
    //        public _deliveryaddress? _distination { get; set; }







    //        // }; // --> do not use that cause --> you make it abestract to tell compiler that you will --> emplement it later not now 
    //        // ----> so just define it here ----> and override it later with -->  code later 

    //        //---------------------------------------------------------------------------------------------------------------
    //        //---------------------------------------- important rawaaaaaaaan -----------------------------------------------
    //        //---------------------------------------------------------------------------------------------------------------




    //        public static int TotalShipmentsCreated;

    //        static _shipment()   // --> بينفذ مرة واحدة بس تلقائي, مينفعش تناديه انتي
    //        {
    //            TotalShipmentsCreated = 0;
    //            Console.WriteLine("Shipment System Initialized");
    //        }



    //        public static int GetTotalShipmentsCreated()
    //        {
    //            return TotalShipmentsCreated;
    //        }

    //        public abstract decimal _estimatedcost { get; }
    //        public abstract void printshipment();

    //        // =============== جديد: Object Copying ===============
    //        public _shipment CopyShipment()
    //        {
    //            return ShallowCopy();
    //        }

    //        public _shipment ShallowCopy()
    //        {
    //            return (_shipment)this.MemberwiseClone();
    //        }

    //        public _shipment DeepCopy()
    //        {
    //            _shipment copy = (_shipment)this.MemberwiseClone();

    //            if (this._distination != null)
    //            {
    //                copy._distination = new _deliveryaddress
    //                {
    //                    street = this._distination.street,
    //                    city = this._distination.city,
    //                    country = this._distination.country
    //                };
    //            }

    //            return copy;
    //        }

    //        // =============== جديد: partial method declaration ===============
    //        partial void OnTrackingStatusChanged(string newStatus);




    //    }
    //    public class _standerdshipment : _shipment, ITtrackable, IInsurable   // --> خليته يورث من كلاس معينه وكمان يطبق عقد معين مهم لازم انه يلتزم  بيه 

    //    // ----> there is error --> will appear --> cause the c# --> tell as noe where the emplementation of the method that you write it in the shipment  
    //    {  // wiil give me error if iam dont --> emplement the things that iam making it abstract in top ----> so be carful 
    //        public override decimal _estimatedcost
    //        {
    //            get
    //            {
    //                return 95;
    //            }

    //        }

    //        public override void printshipment()
    //        {

    //            Console.WriteLine("---------->  standerd  shipment  <-----------");
    //            Console.WriteLine($" tracking code is : {trackingcode}  ");
    //            Console.WriteLine($" description is   :  {description} ");
    //            Console.WriteLine($" estimated cost is : {_estimatedcost}  EGP ");

    //        }


    //        public decimal calculateInsurance()
    //        {
    //            return _estimatedcost * 0.05m; // ---> do not forget to add (m) <---------------------------------مهمه 
    //        }

    //    }

    //    public class _expressshipment : _shipment, ITtrackable, IInsurable  // ---->  خليت الشاحنه دي تورث من كلاس معينه وكمان خليتها تمشس على عقد معين لازم انها تلتزم بيه زتعمل لها امبليمينيشن 
    //    {
    //        // befor emplement things --> that you make it abstruct in the top --> will give you error 
    //        // so emplemment them frist --> by using --> override 

    //        public decimal extra_fee { get; set; }  // ------> this is extra money --> just exist in the express shipment 

    //        public override decimal _estimatedcost
    //        {
    //            get
    //            {
    //                return 100;
    //            }

    //        }

    //        public override void printshipment()
    //        {
    //            Console.WriteLine(" ----------> express shipment <-------------");
    //            Console.WriteLine($"  tracking code is  :  {trackingcode}  ");
    //            Console.WriteLine($" extra fee is :  {extra_fee}");
    //            Console.WriteLine($" estimated cost is :  {_estimatedcost}");

    //        }




    //        public decimal calculateInsurance()
    //        {
    //            return _estimatedcost * 0.08m; // ---> do not forget to add (m) <---------------------------------مهمه
    //        }


    //    }


    //    public class _internationalshipment : _shipment, ITtrackable, IInsurable
    //    // نفس الحاجه برضو هنا هخليه يلتزم على نفس العقد هيظهر ايرور مش هيتحل غير لمي اعمله امبليمنتيشن 
    //    {
    //        public override decimal _estimatedcost
    //        {
    //            get
    //            {
    //                return 260;
    //            }

    //        }

    //        public override void printshipment()
    //        {

    //            Console.WriteLine("---------->  international  shipment  <-----------");
    //            Console.WriteLine($" tracking code is : {trackingcode}  ");
    //            Console.WriteLine($" destination  is   :  {_distination?.country} ");
    //            Console.WriteLine($" estimated cost is : {_estimatedcost}  EGP ");

    //        }






    //        public decimal calculateInsurance()
    //        {
    //            return _estimatedcost * 0.12m; // ---> do not forget to add (m) <---------------------------------مهمه
    //        }

    //    }

    //    public static class DeliveryUtilities
    //    {
    //        public static void PrintSeparator()
    //        {
    //            Console.WriteLine("=========================================");
    //        }

    //        public static void PrintSystemTitle(string title)
    //        {
    //            PrintSeparator();
    //            Console.WriteLine(title);
    //            PrintSeparator();
    //        }
    //    }


    //    public static class ShipmentExtensions
    //    {
    //        public static string GetSummary(this _shipment shipment)
    //        {
    //            string type = shipment.GetType().Name.Replace("_", "");
    //            if (type.Length > 0)
    //                type = char.ToUpper(type[0]) + type.Substring(1);

    //            return $"{shipment.trackingcode} | {type} | {shipment.weight} KG | {shipment.getTrackingStatus()}";
    //        }

    //        public static bool IsDelivered(this _shipment shipment)
    //        {
    //            return shipment.getTrackingStatus() == "Delivered";
    //        }
    //    }

    //    public interface ITtrackable //  -->    عقد  محتاجه العربيات تلتزم بيه بس لازم اعرفها انها هتلتزم بيه الاول 
    //    {
    //        string getTrackingStatus();   // ----->  اي حد عنده عقد الانترفيس ده فوق لازم يكون عنده الفانكشن الي بتقولي حاله الشاحنه ايه بالظبط 
    //                                      // ----->  بيبقى عقد مهم لازم التزم بيه فوق لو حطيته عند تي كلاس هيقعد يظهر ايرور لحد ما اعمل لام الفانكشن دي امبليمنتيشن فوق 
    //    }


    //    public interface IInsurable
    //    {
    //        decimal calculateInsurance();  // ---->  بتقول اي شاحنه عندها العقد ده لازم يكون عنده الفانكشن الي بتحسب التامين 
    //    }


    //    public class _deliverycenter()  // ---> i will use --> array now not --> list  ---> cause iam just only have --> just 3 shipment 
    //    {
    //        private _shipment[] shipments = new _shipment[3];
    //        private int count = 0;

    //        public void addshipment(_shipment _shipment)
    //        {
    //            shipments[count] = _shipment;

    //            count++;
    //        }

    //        public void printtrackingstatueses()
    //        {

    //            for (int i = 0; i < count; i++)
    //            {
    //                ITtrackable shipment = (ITtrackable)shipments[i];
    //                Console.WriteLine(shipment.getTrackingStatus());

    //            }
    //        }
    //    }

    //public class Deliveryreport
    //{
    //    public void printInsurance(IInsurable shipment)
    //    {

    //        Console.WriteLine(shipment.calculateInsurance());
    //    }

    //    public void printshipment(ITtrackable shipment)
    //    {
    //        Console.WriteLine((shipment.getTrackingStatus()));
    //    }
    //}

    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region main

            //    // =========================
            //    // 1. Create Standard Shipment
            //    // =========================

            //    _standerdshipment standard = new _standerdshipment();

            //    standard.trackingcode = "SH001";
            //    standard.description = "Laptop";
            //    standard.weight = 5;
            //    standard.deliveryfee = 20;

            //    standard._distination = new _deliveryaddress();

            //    standard._distination.street = "Main Street";
            //    standard._distination.city = "Cairo";
            //    standard._distination.country = "Egypt";


            //    // =========================
            //    // 2. Create Express Shipment
            //    // =========================

            //    _expressshipment express = new _expressshipment();

            //    express.trackingcode = "SH002";
            //    express.description = "Phone";
            //    express.weight = 5;
            //    express.deliveryfee = 30;
            //    express.extra_fee = 30;

            //    express._distination = new _deliveryaddress();

            //    express._distination.street = "Nile Street";
            //    express._distination.city = "Cairo";
            //    express._distination.country = "Egypt";


            //    // =========================
            //    // 3. Create International Shipment
            //    // =========================

            //    _internationalshipment international =
            //        new _internationalshipment();

            //    international.trackingcode = "SH003";
            //    international.description = "Documents";
            //    international.weight = 10;
            //    international.deliveryfee = 50;

            //    international._distination = new _deliveryaddress();

            //    international._distination.street = "Main Street";
            //    international._distination.city = "Berlin";
            //    international._distination.country = "Germany";


            //    // =========================
            //    // 4. Create Delivery Center
            //    // =========================

            //    _deliverycenter center = new _deliverycenter();

            //    center.addshipment(standard);
            //    center.addshipment(express);
            //    center.addshipment(international);


            //    // =========================
            //    // 5. Print Shipment Details
            //    // =========================

            //    Console.WriteLine("===== SHIPMENTS =====");

            //    standard.printshipment();

            //    Console.WriteLine();

            //    express.printshipment();

            //    Console.WriteLine();

            //    international.printshipment();


            //    // =========================
            //    // 6. Print Tracking Statuses
            //    // =========================

            //    Console.WriteLine();
            //    Console.WriteLine("===== TRACKING STATUSES =====");

            //    center.printtrackingstatueses();


            //    // =========================
            //    // 7. Create Delivery Report
            //    // =========================

            //    Deliveryreport report = new Deliveryreport();


            //    // =========================
            //    // 8. Print Insurance
            //    // =========================

            //    Console.WriteLine();
            //    Console.WriteLine("===== INSURANCE =====");

            //    report.printInsurance(standard);
            //    report.printInsurance(express);
            //    report.printInsurance(international);


            //    // =========================
            //    // 9. ITrackable Array
            //    // =========================

            //    ITtrackable[] trackableShipments =
            //    {
            //    standard,
            //    express,
            //    international
            //};

            //    Console.WriteLine();
            //    Console.WriteLine("===== ITRACKABLE ARRAY =====");

            //    foreach (ITtrackable shipment in trackableShipments)
            //    {
            //        report.printshipment(shipment);
            //    }


            //    // =========================
            //    // 10. IInsurable Array
            //    // =========================

            //    IInsurable[] insurableShipments =
            //    {
            //    standard,
            //    express,
            //    international
            //};

            //    Console.WriteLine();
            //    Console.WriteLine("===== IINSURABLE ARRAY =====");

            //    foreach (IInsurable shipment in insurableShipments)
            //    {
            //        Console.WriteLine(shipment.calculateInsurance());
            //    }

            //    Console.WriteLine("-----------------------------------------------------");
            //    Console.WriteLine("------------------------------------------------------");

            //    // ===== Object Copying =====
            //    Console.WriteLine();
            //    Console.WriteLine($"Original Shipment  : {standard.trackingcode}");
            //    _shipment referenceCopy = standard;
            //    Console.WriteLine($"Assigned Shipment  : {referenceCopy.trackingcode}");
            //    Console.WriteLine($"Same Object : {ReferenceEquals(standard, referenceCopy)}");

            //    _shipment shallow = standard.ShallowCopy();
            //    Console.WriteLine($"Original Address : {standard._distination?.city}");
            //    shallow._distination!.city = "Giza";
            //    Console.WriteLine($"After change -> Original: {standard._distination?.city} | Copy: {shallow._distination?.city}");
            //    Console.WriteLine($"Same Address Object : {ReferenceEquals(standard._distination, shallow._distination)}");
            //    standard._distination!.city = "Cairo"; // رجعناها زي ما كانت

            //    _shipment deep = standard.DeepCopy();
            //    deep._distination!.city = "Giza";
            //    Console.WriteLine($"After change -> Original: {standard._distination?.city} | Copy: {deep._distination?.city}");
            //    Console.WriteLine($"Same Address Object : {ReferenceEquals(standard._distination, deep._distination)}");

            //    // ===== Static counter =====
            //    Console.WriteLine($"Total Shipments Created : {_shipment.GetTotalShipmentsCreated()}");

            //    // ===== Partial method demo =====
            //    express.UpdateTrackingStatus("Out For Delivery");

            //    // ===== Extension methods =====
            //    Console.WriteLine(standard.GetSummary());
            //    Console.WriteLine($"Is delivered? {standard.IsDelivered()}");


            #endregion
        }
    }
}

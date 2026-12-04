using System;

public class CustomStack<T>
{
    private T[] _items;
    private int _count;
    private readonly int _maxCapacity;
    private const int InitialCapacity = 4;

    public CustomStack(int maxCapacity = 10000)
    {
        if (maxCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCapacity), "Capacity must be positive.");
        _maxCapacity = maxCapacity;
        _items = new T[Math.Min(InitialCapacity, maxCapacity)];
    }

    public int Count { get { return _count; } }
    public bool IsEmpty { get { return _count == 0; } }
    public bool IsFull { get { return _count == _maxCapacity; } }

    public void Push(T item)
    {
        if (IsFull)
            throw new InvalidOperationException("Stack overflow: the stack reached its maximum capacity.");
        if (_count == _items.Length)
            Resize();
        _items[_count++] = item;
    }

    public T Pop()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Stack underflow: cannot Pop from an empty stack.");
        T item = _items[--_count];
        _items[_count] = default(T);
        return item;
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Stack is empty: nothing to Peek.");
        return _items[_count - 1];
    }

    public void Clear()
    {
        Array.Clear(_items, 0, _count);
        _count = 0;
    }

    public T[] ToArray()
    {
        T[] copy = new T[_count];
        for (int i = 0, j = _count - 1; i < copy.Length; i++, j--)
            copy[i] = _items[j];
        return copy;
    }

    private void Resize()
    {
        T[] bigger = new T[Math.Min(_items.Length * 2, _maxCapacity)];
        Array.Copy(_items, bigger, _count);
        _items = bigger;
    }
}


public class CustomQueue<T>
{
    private class Node
    {
        public readonly T Value;
        public Node Next;
        public Node(T value) { Value = value; }
    }

    private Node _head;
    private Node _tail;
    private int _count;

    public int Count { get { return _count; } }
    public bool IsEmpty { get { return _count == 0; } }

    public void Enqueue(T item)
    {
        Node node = new Node(item);
        if (_tail == null)
            _head = node;
        else
            _tail.Next = node;
        _tail = node;
        _count++;
    }

    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Queue underflow: cannot Dequeue from an empty queue.");
        T value = _head.Value;
        _head = _head.Next;
        if (_head == null)
            _tail = null;
        _count--;
        return value;
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Queue is empty: nothing to Peek.");
        return _head.Value;
    }

    public T[] ToArray()
    {
        T[] copy = new T[_count];
        int i = 0;
        for (Node cur = _head; cur != null; cur = cur.Next)
            copy[i++] = cur.Value;
        return copy;
    }
}


public class CustomPriorityQueue<T>
{
    private struct Entry
    {
        public T Item;
        public int Priority;
        public long Order;
    }

    private Entry[] _heap;
    private int _count;
    private long _nextOrder;
    private const int InitialCapacity = 8;

    public CustomPriorityQueue()
    {
        _heap = new Entry[InitialCapacity];
    }

    public int Count { get { return _count; } }
    public bool IsEmpty { get { return _count == 0; } }

    public void Enqueue(T item, int priority)
    {
        if (_count == _heap.Length)
            Grow();
        Entry e = new Entry { Item = item, Priority = priority, Order = _nextOrder++ };
        SiftUp(_count++, e);
    }

    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Priority queue underflow: no elements to Dequeue.");
        T top = _heap[0].Item;
        Entry last = _heap[--_count];
        _heap[_count] = default(Entry);
        if (_count > 0)
            SiftDown(0, last);
        return top;
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Priority queue is empty: nothing to Peek.");
        return _heap[0].Item;
    }

    public T[] ToSortedArray()
    {
        CustomPriorityQueue<T> clone = new CustomPriorityQueue<T>();
        clone._heap = new Entry[_heap.Length];
        Array.Copy(_heap, clone._heap, _count);
        clone._count = _count;
        clone._nextOrder = _nextOrder;

        T[] result = new T[_count];
        for (int i = 0; i < result.Length; i++)
            result[i] = clone.Dequeue();
        return result;
    }

    private static bool IsHigher(Entry a, Entry b)
    {
        return a.Priority != b.Priority ? a.Priority < b.Priority : a.Order < b.Order;
    }

    private void SiftUp(int index, Entry e)
    {
        while (index > 0)
        {
            int parent = (index - 1) >> 1;
            if (!IsHigher(e, _heap[parent]))
                break;
            _heap[index] = _heap[parent];
            index = parent;
        }
        _heap[index] = e;
    }

    private void SiftDown(int index, Entry e)
    {
        while (true)
        {
            int left = (index << 1) + 1;
            if (left >= _count)
                break;
            int right = left + 1;
            int best = (right < _count && IsHigher(_heap[right], _heap[left])) ? right : left;
            if (!IsHigher(_heap[best], e))
                break;
            _heap[index] = _heap[best];
            index = best;
        }
        _heap[index] = e;
    }

    private void Grow()
    {
        Entry[] bigger = new Entry[_heap.Length * 2];
        Array.Copy(_heap, bigger, _count);
        _heap = bigger;
    }
}


public class CustomSet<T>
{
    private class Node
    {
        public readonly T Value;
        public readonly int Hash;
        public Node Next;
        public Node(T value, int hash, Node next) { Value = value; Hash = hash; Next = next; }
    }

    private Node[] _buckets;
    private int _count;

    public CustomSet(int capacity = 8)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be positive.");
        _buckets = new Node[capacity];
    }

    public int Count { get { return _count; } }
    public bool IsEmpty { get { return _count == 0; } }

    private static int HashOf(T value)
    {
        if (value == null)
            throw new ArgumentNullException(nameof(value));
        return value.GetHashCode() & 0x7FFFFFFF;
    }

    public bool Add(T value)
    {
        int hash = HashOf(value);
        int idx = hash % _buckets.Length;
        for (Node cur = _buckets[idx]; cur != null; cur = cur.Next)
            if (cur.Hash == hash && Equals(cur.Value, value))
                return false;
        if ((_count + 1) * 4 > _buckets.Length * 3)
        {
            Resize();
            idx = hash % _buckets.Length;
        }
        _buckets[idx] = new Node(value, hash, _buckets[idx]);
        _count++;
        return true;
    }

    public bool Contains(T value)
    {
        int hash = HashOf(value);
        for (Node cur = _buckets[hash % _buckets.Length]; cur != null; cur = cur.Next)
            if (cur.Hash == hash && Equals(cur.Value, value))
                return true;
        return false;
    }

    public bool Remove(T value)
    {
        int hash = HashOf(value);
        int idx = hash % _buckets.Length;
        Node prev = null;
        for (Node cur = _buckets[idx]; cur != null; prev = cur, cur = cur.Next)
        {
            if (cur.Hash == hash && Equals(cur.Value, value))
            {
                if (prev == null)
                    _buckets[idx] = cur.Next;
                else
                    prev.Next = cur.Next;
                _count--;
                return true;
            }
        }
        return false;
    }

    public CustomSet<T> Union(CustomSet<T> other)
    {
        if (other == null) throw new ArgumentNullException(nameof(other));
        CustomSet<T> result = new CustomSet<T>();
        T[] mine = ToArray();
        T[] theirs = other.ToArray();
        for (int i = 0; i < mine.Length; i++) result.Add(mine[i]);
        for (int i = 0; i < theirs.Length; i++) result.Add(theirs[i]);
        return result;
    }

    public CustomSet<T> Intersection(CustomSet<T> other)
    {
        if (other == null) throw new ArgumentNullException(nameof(other));
        CustomSet<T> result = new CustomSet<T>();
        T[] mine = ToArray();
        for (int i = 0; i < mine.Length; i++)
            if (other.Contains(mine[i]))
                result.Add(mine[i]);
        return result;
    }

    public CustomSet<T> Difference(CustomSet<T> other)
    {
        if (other == null) throw new ArgumentNullException(nameof(other));
        CustomSet<T> result = new CustomSet<T>();
        T[] mine = ToArray();
        for (int i = 0; i < mine.Length; i++)
            if (!other.Contains(mine[i]))
                result.Add(mine[i]);
        return result;
    }

    public T[] ToArray()
    {
        T[] copy = new T[_count];
        int k = 0;
        for (int i = 0; i < _buckets.Length; i++)
            for (Node cur = _buckets[i]; cur != null; cur = cur.Next)
                copy[k++] = cur.Value;
        return copy;
    }

    private void Resize()
    {
        Node[] bigger = new Node[_buckets.Length * 2];
        for (int i = 0; i < _buckets.Length; i++)
        {
            Node cur = _buckets[i];
            while (cur != null)
            {
                Node next = cur.Next;
                int idx = cur.Hash % bigger.Length;
                cur.Next = bigger[idx];
                bigger[idx] = cur;
                cur = next;
            }
        }
        _buckets = bigger;
    }
}


public class CustomMap<TKey, TValue>
{
    private class Entry
    {
        public readonly TKey Key;
        public readonly int Hash;
        public TValue Value;
        public Entry Next;
        public Entry(TKey key, int hash, TValue value, Entry next)
        {
            Key = key; Hash = hash; Value = value; Next = next;
        }
    }

    private Entry[] _buckets;
    private int _count;
    private int _collisionCount;

    public CustomMap(int capacity = 16)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be positive.");
        _buckets = new Entry[capacity];
    }

    public int Count { get { return _count; } }
    public int BucketCount { get { return _buckets.Length; } }
    public int CollisionCount { get { return _collisionCount; } }

    private static int HashOf(TKey key)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));
        return key.GetHashCode() & 0x7FFFFFFF;
    }

    private Entry Find(TKey key)
    {
        int hash = HashOf(key);
        for (Entry cur = _buckets[hash % _buckets.Length]; cur != null; cur = cur.Next)
            if (cur.Hash == hash && Equals(cur.Key, key))
                return cur;
        return null;
    }

    public void Put(TKey key, TValue value)
    {
        int hash = HashOf(key);
        int idx = hash % _buckets.Length;
        for (Entry cur = _buckets[idx]; cur != null; cur = cur.Next)
        {
            if (cur.Hash == hash && Equals(cur.Key, key))
            {
                cur.Value = value;
                return;
            }
        }
        if ((_count + 1) * 4 > _buckets.Length * 3)
        {
            Resize();
            idx = hash % _buckets.Length;
        }
        if (_buckets[idx] != null)
            _collisionCount++;
        _buckets[idx] = new Entry(key, hash, value, _buckets[idx]);
        _count++;
    }

    public bool TryGet(TKey key, out TValue value)
    {
        Entry e = Find(key);
        if (e == null)
        {
            value = default(TValue);
            return false;
        }
        value = e.Value;
        return true;
    }

    public TValue Get(TKey key)
    {
        Entry e = Find(key);
        if (e == null)
            throw new ArgumentException("Key not found in map.");
        return e.Value;
    }

    public bool ContainsKey(TKey key)
    {
        return Find(key) != null;
    }

    public bool Remove(TKey key)
    {
        int hash = HashOf(key);
        int idx = hash % _buckets.Length;
        Entry prev = null;
        for (Entry cur = _buckets[idx]; cur != null; prev = cur, cur = cur.Next)
        {
            if (cur.Hash == hash && Equals(cur.Key, key))
            {
                if (prev == null)
                    _buckets[idx] = cur.Next;
                else
                    prev.Next = cur.Next;
                _count--;
                return true;
            }
        }
        return false;
    }

    public TKey[] Keys()
    {
        TKey[] keys = new TKey[_count];
        int k = 0;
        for (int i = 0; i < _buckets.Length; i++)
            for (Entry cur = _buckets[i]; cur != null; cur = cur.Next)
                keys[k++] = cur.Key;
        return keys;
    }

    private void Resize()
    {
        Entry[] bigger = new Entry[_buckets.Length * 2];
        for (int i = 0; i < _buckets.Length; i++)
        {
            Entry cur = _buckets[i];
            while (cur != null)
            {
                Entry next = cur.Next;
                int idx = cur.Hash % bigger.Length;
                cur.Next = bigger[idx];
                bigger[idx] = cur;
                cur = next;
            }
        }
        _buckets = bigger;
    }
}


public class Patient
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public int Age { get; private set; }
    public string Complaint { get; private set; }
    public int TriageLevel { get; private set; }

    public Patient(string id, string name, int age, string complaint, int triageLevel)
    {
        Id = id;
        Name = name;
        Age = age;
        Complaint = complaint;
        TriageLevel = triageLevel;
    }

    public static string TriageName(int level)
    {
        switch (level)
        {
            case 1: return "1-Resuscitation (Critical)";
            case 2: return "2-Emergent (Critical)";
            case 3: return "3-Urgent";
            case 4: return "4-Less Urgent";
            case 5: return "5-Non-Urgent";
            default: return "Unknown";
        }
    }

    public override string ToString()
    {
        return Id + " | " + Name + " (" + Age + ") | " + Complaint + " | " + TriageName(TriageLevel);
    }
}

public class MedicalAction
{
    public string PatientId { get; private set; }
    public string Description { get; private set; }
    public DateTime Time { get; private set; }

    public MedicalAction(string patientId, string description)
    {
        PatientId = patientId;
        Description = description;
        Time = DateTime.Now;
    }

    public override string ToString()
    {
        return "[" + Time.ToString("HH:mm:ss") + "] " + PatientId + " -> " + Description;
    }
}

public class MedicalRecord
{
    private readonly CustomStack<string> _history = new CustomStack<string>(500);

    public string PatientId { get; private set; }
    public string PatientName { get; private set; }

    public MedicalRecord(string patientId, string patientName)
    {
        PatientId = patientId;
        PatientName = patientName;
    }

    public int EntryCount { get { return _history.Count; } }

    public void AddEntry(string entry)
    {
        _history.Push(entry);
    }

    public bool RemoveLatestEntry()
    {
        if (_history.IsEmpty)
            return false;
        _history.Pop();
        return true;
    }

    public string[] GetHistory()
    {
        return _history.ToArray();
    }
}


public class HospitalSystem
{
    private readonly CustomPriorityQueue<Patient> _emergencyQueue = new CustomPriorityQueue<Patient>();
    private readonly CustomQueue<Patient> _outpatientQueue = new CustomQueue<Patient>();
    private readonly CustomQueue<Patient> _pharmacyQueue = new CustomQueue<Patient>();
    private readonly CustomStack<MedicalAction> _actionLog = new CustomStack<MedicalAction>(1000);
    private readonly CustomSet<string> _activeContagions = new CustomSet<string>();
    private readonly CustomSet<string> _licenseIds = new CustomSet<string>();
    private readonly CustomMap<string, MedicalRecord> _records = new CustomMap<string, MedicalRecord>();
    private int _patientCounter;

    public int EmergencyCount { get { return _emergencyQueue.Count; } }
    public int OutpatientCount { get { return _outpatientQueue.Count; } }
    public int PharmacyCount { get { return _pharmacyQueue.Count; } }
    public int ActionLogCount { get { return _actionLog.Count; } }
    public int TotalPatients { get { return _records.Count; } }
    public int RecordMapCollisions { get { return _records.CollisionCount; } }

    public Patient RegisterPatient(string name, int age, string complaint, int triageLevel)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Patient name cannot be empty.");
        if (string.IsNullOrWhiteSpace(complaint))
            throw new ArgumentException("Complaint cannot be empty.");
        if (age < 0 || age > 130)
            throw new ArgumentException("Age must be between 0 and 130.");
        if (triageLevel < 1 || triageLevel > 5)
            throw new ArgumentException("Triage level must be between 1 and 5.");

        string id = "P-" + (++_patientCounter).ToString("D4");
        Patient p = new Patient(id, name.Trim(), age, complaint.Trim(), triageLevel);

        _records.Put(id, new MedicalRecord(id, p.Name));
        if (triageLevel <= 3)
            _emergencyQueue.Enqueue(p, triageLevel);
        else
            _outpatientQueue.Enqueue(p);
        return p;
    }

    public Patient TreatNextEmergency()
    {
        if (_emergencyQueue.IsEmpty) return null;
        EnsureLogHasRoom();
        Patient p = _emergencyQueue.Dequeue();
        Log(_records.Get(p.Id), "Emergency treatment (" + Patient.TriageName(p.TriageLevel) + ") for " + p.Complaint);
        return p;
    }

    public Patient CallNextOutpatient()
    {
        if (_outpatientQueue.IsEmpty) return null;
        EnsureLogHasRoom();
        Patient p = _outpatientQueue.Dequeue();
        Log(_records.Get(p.Id), "Outpatient consultation for " + p.Complaint);
        _pharmacyQueue.Enqueue(p);
        return p;
    }

    public Patient PharmacyPickup()
    {
        if (_pharmacyQueue.IsEmpty) return null;
        EnsureLogHasRoom();
        Patient p = _pharmacyQueue.Dequeue();
        Log(_records.Get(p.Id), "Medicine picked up at pharmacy");
        return p;
    }

    public bool RecordProcedure(string patientId, string description)
    {
        if (string.IsNullOrWhiteSpace(patientId) || string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Patient ID and description are required.");
        MedicalRecord record;
        if (!_records.TryGet(patientId.Trim().ToUpper(), out record))
            return false;
        EnsureLogHasRoom();
        Log(record, description.Trim());
        return true;
    }

    public bool UndoLastAction(out string undone)
    {
        if (_actionLog.IsEmpty)
        {
            undone = "Nothing to undo.";
            return false;
        }
        MedicalAction action = _actionLog.Pop();
        MedicalRecord record;
        if (_records.TryGet(action.PatientId, out record))
            record.RemoveLatestEntry();
        undone = action.ToString();
        return true;
    }

    public MedicalRecord LookupRecord(string patientId)
    {
        if (string.IsNullOrWhiteSpace(patientId)) return null;
        MedicalRecord r;
        return _records.TryGet(patientId.Trim().ToUpper(), out r) ? r : null;
    }

    public bool ReportContagion(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Contagion name cannot be empty.");
        return _activeContagions.Add(name.Trim().ToUpper());
    }

    public bool ClearContagion(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        return _activeContagions.Remove(name.Trim().ToUpper());
    }

    public string[] GetContagions() { return _activeContagions.ToArray(); }

    public bool RegisterLicense(string licenseId)
    {
        if (string.IsNullOrWhiteSpace(licenseId)) throw new ArgumentException("License ID cannot be empty.");
        return _licenseIds.Add(licenseId.Trim().ToUpper());
    }

    public string[] GetLicenses() { return _licenseIds.ToArray(); }

    public Patient[] GetEmergencySnapshot() { return _emergencyQueue.ToSortedArray(); }
    public Patient[] GetOutpatientSnapshot() { return _outpatientQueue.ToArray(); }
    public Patient[] GetPharmacySnapshot() { return _pharmacyQueue.ToArray(); }
    public MedicalAction[] GetActionLogSnapshot() { return _actionLog.ToArray(); }

    private void Log(MedicalRecord record, string description)
    {
        _actionLog.Push(new MedicalAction(record.PatientId, description));
        record.AddEntry(description);
    }

    private void EnsureLogHasRoom()
    {
        if (_actionLog.IsFull)
            throw new InvalidOperationException("Action log is full. Undo or clear actions first.");
    }
}


class Program
{
    static int _passed;
    static int _failed;

    static void Main()
    {
        HospitalSystem hospital = new HospitalSystem();
        bool running = true;

        while (running)
        {
            PrintMenu(hospital);
            int choice = ReadInt("Choose an option: ", 0, 13);
            Console.WriteLine();
            try
            {
                switch (choice)
                {
                    case 1: RegisterPatientUI(hospital); break;
                    case 2: TreatEmergencyUI(hospital); break;
                    case 3: CallOutpatientUI(hospital); break;
                    case 4: PharmacyUI(hospital); break;
                    case 5: RecordProcedureUI(hospital); break;
                    case 6: UndoUI(hospital); break;
                    case 7: ViewQueuesUI(hospital); break;
                    case 8: LookupUI(hospital); break;
                    case 9: ContagionUI(hospital); break;
                    case 10: LicenseUI(hospital); break;
                    case 11: SetOperationsDemo(); break;
                    case 12: LoadSampleData(hospital); break;
                    case 13: RunSelfTests(); break;
                    case 0: running = false; break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("  [!] Error: " + ex.Message);
            }

            if (running)
            {
                Console.WriteLine();
                Console.Write("Press Enter to continue...");
                Console.ReadLine();
            }
        }
        Console.WriteLine("System closed. Goodbye.");
    }

    static void PrintMenu(HospitalSystem h)
    {
        Console.WriteLine();
        Console.WriteLine("==============================================================");
        Console.WriteLine("  HOSPITAL EMERGENCY ROOM & PATIENT MANAGEMENT SYSTEM");
        Console.WriteLine("  ER waiting: " + h.EmergencyCount + " | Outpatient: " + h.OutpatientCount +
                          " | Pharmacy: " + h.PharmacyCount + " | Patients on file: " + h.TotalPatients);
        Console.WriteLine("==============================================================");
        Console.WriteLine("  1. Register new patient (auto-triage)");
        Console.WriteLine("  2. Treat next EMERGENCY patient       [Priority Queue]");
        Console.WriteLine("  3. Call next OUTPATIENT consultation  [Queue]");
        Console.WriteLine("  4. Pharmacy pickup                    [Queue]");
        Console.WriteLine("  5. Record a medical procedure         [Stack]");
        Console.WriteLine("  6. Undo last action                   [Stack]");
        Console.WriteLine("  7. View all waiting lines");
        Console.WriteLine("  8. Look up patient medical record     [Map]");
        Console.WriteLine("  9. Active contagion registry          [Set]");
        Console.WriteLine(" 10. Register doctor license ID         [Set]");
        Console.WriteLine(" 11. Set operations demo (Union / Intersection / Difference)");
        Console.WriteLine(" 12. Load sample data");
        Console.WriteLine(" 13. Run ADT self-tests");
        Console.WriteLine("  0. Exit");
    }

    static void RegisterPatientUI(HospitalSystem h)
    {
        string name = ReadText("Patient name: ");
        int age = ReadInt("Age (0-130): ", 0, 130);
        string complaint = ReadText("Complaint: ");
        Console.WriteLine("Triage: 1=Resuscitation 2=Emergent 3=Urgent 4=Less urgent 5=Non-urgent");
        int level = ReadInt("Triage level (1-5): ", 1, 5);

        Patient p = h.RegisterPatient(name, age, complaint, level);
        Console.WriteLine("  Registered " + p.Id + " -> " + (level <= 3 ? "Emergency priority queue" : "Outpatient queue"));
    }

    static void TreatEmergencyUI(HospitalSystem h)
    {
        Patient p = h.TreatNextEmergency();
        Console.WriteLine(p == null ? "  No emergency patients waiting." : "  Now treating: " + p);
    }

    static void CallOutpatientUI(HospitalSystem h)
    {
        Patient p = h.CallNextOutpatient();
        Console.WriteLine(p == null ? "  No outpatients waiting." : "  Consulting: " + p + "  (sent to pharmacy line)");
    }

    static void PharmacyUI(HospitalSystem h)
    {
        Patient p = h.PharmacyPickup();
        Console.WriteLine(p == null ? "  Pharmacy line is empty." : "  Medicine released to: " + p);
    }

    static void RecordProcedureUI(HospitalSystem h)
    {
        string id = ReadText("Patient ID (e.g. P-0001): ");
        string desc = ReadText("Procedure / action: ");
        Console.WriteLine(h.RecordProcedure(id, desc) ? "  Procedure recorded." : "  Patient ID not found.");
    }

    static void UndoUI(HospitalSystem h)
    {
        string msg;
        bool ok = h.UndoLastAction(out msg);
        Console.WriteLine(ok ? "  Undone: " + msg : "  " + msg);
    }

    static void ViewQueuesUI(HospitalSystem h)
    {
        PrintPatients("EMERGENCY (priority order)", h.GetEmergencySnapshot());
        PrintPatients("OUTPATIENT (first come, first served)", h.GetOutpatientSnapshot());
        PrintPatients("PHARMACY PICKUP", h.GetPharmacySnapshot());

        MedicalAction[] log = h.GetActionLogSnapshot();
        Console.WriteLine("--- ACTION LOG (newest first) ---");
        if (log.Length == 0) Console.WriteLine("  (empty)");
        for (int i = 0; i < log.Length; i++)
            Console.WriteLine("  " + log[i]);
    }

    static void LookupUI(HospitalSystem h)
    {
        string id = ReadText("Patient ID: ");
        MedicalRecord r = h.LookupRecord(id);
        if (r == null)
        {
            Console.WriteLine("  No record found.");
            return;
        }
        Console.WriteLine("  Record for " + r.PatientId + " - " + r.PatientName + " (" + r.EntryCount + " entries)");
        string[] history = r.GetHistory();
        if (history.Length == 0) Console.WriteLine("  (no history yet)");
        for (int i = 0; i < history.Length; i++)
            Console.WriteLine("   - " + history[i]);
    }

    static void ContagionUI(HospitalSystem h)
    {
        Console.WriteLine("  a) Report contagion   b) Clear contagion   c) List");
        string pick = ReadText("Choice: ").ToLower();
        if (pick == "a")
        {
            string n = ReadText("Contagion name: ");
            Console.WriteLine(h.ReportContagion(n) ? "  Added to registry." : "  Already registered (duplicate rejected).");
        }
        else if (pick == "b")
        {
            string n = ReadText("Contagion name: ");
            Console.WriteLine(h.ClearContagion(n) ? "  Removed from registry." : "  Not found in registry.");
        }
        else
        {
            PrintList("ACTIVE CONTAGIONS", h.GetContagions());
        }
    }

    static void LicenseUI(HospitalSystem h)
    {
        string id = ReadText("Doctor license ID: ");
        Console.WriteLine(h.RegisterLicense(id) ? "  License registered." : "  License already exists (duplicate rejected).");
        PrintList("REGISTERED LICENSES", h.GetLicenses());
    }

    static void SetOperationsDemo()
    {
        CustomSet<string> wardA = new CustomSet<string>();
        wardA.Add("COVID-19"); wardA.Add("INFLUENZA"); wardA.Add("MEASLES");
        CustomSet<string> wardB = new CustomSet<string>();
        wardB.Add("INFLUENZA"); wardB.Add("TUBERCULOSIS"); wardB.Add("MEASLES");

        PrintList("Ward A", wardA.ToArray());
        PrintList("Ward B", wardB.ToArray());
        PrintList("Union (A or B)", wardA.Union(wardB).ToArray());
        PrintList("Intersection (A and B)", wardA.Intersection(wardB).ToArray());
        PrintList("Difference (A - B)", wardA.Difference(wardB).ToArray());
    }

    static void LoadSampleData(HospitalSystem h)
    {
        h.RegisterPatient("Maria Santos", 54, "Chest pain", 2);
        h.RegisterPatient("Juan Dela Cruz", 30, "Sprained ankle", 4);
        h.RegisterPatient("Ana Reyes", 8, "High fever", 3);
        h.RegisterPatient("Pedro Ramos", 67, "Cardiac arrest", 1);
        h.RegisterPatient("Liza Cruz", 22, "Mild cough", 5);
        h.RegisterPatient("Carlo Mendoza", 41, "Severe bleeding", 1);
        h.ReportContagion("COVID-19");
        h.ReportContagion("INFLUENZA");
        h.RegisterLicense("PRC-100234");
        h.RegisterLicense("PRC-100567");
        Console.WriteLine("  Sample data loaded (6 patients, 2 contagions, 2 licenses).");
        Console.WriteLine("  Try option 2: Pedro (Level 1) should be treated first, then Carlo (Level 1), then Maria.");
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            int value;
            if (int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                return value;
            Console.WriteLine("  Please enter a whole number from " + min + " to " + max + ".");
        }
    }

    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
                return line.Trim();
            Console.WriteLine("  Input cannot be empty.");
        }
    }

    static void PrintPatients(string title, Patient[] list)
    {
        Console.WriteLine("--- " + title + " ---");
        if (list.Length == 0) Console.WriteLine("  (empty)");
        for (int i = 0; i < list.Length; i++)
            Console.WriteLine("  " + (i + 1) + ". " + list[i]);
    }

    static void PrintList(string title, string[] items)
    {
        Console.WriteLine("--- " + title + " (" + items.Length + ") ---");
        if (items.Length == 0) Console.WriteLine("  (empty)");
        for (int i = 0; i < items.Length; i++)
            Console.WriteLine("  - " + items[i]);
    }

    static void Check(string name, bool condition)
    {
        if (condition) { _passed++; Console.WriteLine("  [PASS] " + name); }
        else { _failed++; Console.WriteLine("  [FAIL] " + name); }
    }

    static bool Throws(Action action)
    {
        try { action(); return false; }
        catch (Exception) { return true; }
    }

    static void RunSelfTests()
    {
        _passed = 0;
        _failed = 0;

        Console.WriteLine("== STACK ==");
        CustomStack<int> st = new CustomStack<int>(3);
        Check("Pop on empty stack throws (underflow)", Throws(() => st.Pop()));
        Check("Peek on empty stack throws", Throws(() => st.Peek()));
        st.Push(1); st.Push(2); st.Push(3);
        Check("Push beyond max capacity throws (overflow)", Throws(() => st.Push(4)));
        Check("LIFO order: Pop returns 3", st.Pop() == 3);
        Check("Peek returns 2 without removing", st.Peek() == 2 && st.Count == 2);
        int[] copy = st.ToArray();
        copy[0] = 999;
        Check("ToArray returns a copy (encapsulation)", st.Peek() == 2);

        Console.WriteLine("== QUEUE ==");
        CustomQueue<string> q = new CustomQueue<string>();
        Check("Dequeue on empty queue throws", Throws(() => q.Dequeue()));
        q.Enqueue("A"); q.Enqueue("B"); q.Enqueue("C");
        Check("FIFO order: first out is A", q.Dequeue() == "A");
        q.Dequeue(); q.Dequeue();
        Check("Queue empty after removing all", q.IsEmpty);
        q.Enqueue("Z");
        Check("Queue reusable after becoming empty", q.Peek() == "Z");

        Console.WriteLine("== PRIORITY QUEUE ==");
        CustomPriorityQueue<string> pq = new CustomPriorityQueue<string>();
        Check("Dequeue on empty priority queue throws", Throws(() => pq.Dequeue()));
        pq.Enqueue("minor", 5); pq.Enqueue("critical-1", 1); pq.Enqueue("urgent", 3); pq.Enqueue("critical-2", 1);
        Check("Most urgent comes out first", pq.Dequeue() == "critical-1");
        Check("Same priority keeps arrival order (stable)", pq.Dequeue() == "critical-2");
        Check("Next is urgent (3)", pq.Dequeue() == "urgent");
        Check("Last is minor (5)", pq.Dequeue() == "minor");
        for (int i = 0; i < 50; i++) pq.Enqueue("x" + i, 50 - i);
        Check("Heap grows past initial capacity (50 items)", pq.Count == 50 && pq.Peek() == "x49");

        Console.WriteLine("== SET ==");
        CustomSet<int> s1 = new CustomSet<int>();
        CustomSet<int> s2 = new CustomSet<int>();
        Check("Add new element returns true", s1.Add(1));
        Check("Add duplicate returns false", !s1.Add(1));
        s1.Add(2); s1.Add(3);
        s2.Add(3); s2.Add(4);
        Check("Union size = 4", s1.Union(s2).Count == 4);
        Check("Intersection = {3}", s1.Intersection(s2).Count == 1 && s1.Intersection(s2).Contains(3));
        Check("Difference s1 - s2 = {1,2}", s1.Difference(s2).Count == 2 && !s1.Difference(s2).Contains(3));
        Check("Remove existing returns true", s1.Remove(2));
        Check("Remove missing returns false", !s1.Remove(42));
        Check("Add(null) throws", Throws(() => new CustomSet<string>().Add(null)));
        CustomSet<int> big = new CustomSet<int>();
        for (int i = 0; i < 500; i++) big.Add(i);
        Check("Set resizes correctly (500 items)", big.Count == 500 && big.Contains(499));

        Console.WriteLine("== MAP ==");
        CustomMap<int, string> m = new CustomMap<int, string>(8);
        m.Put(0, "a"); m.Put(8, "b"); m.Put(16, "c");
        Check("Collisions are detected (2)", m.CollisionCount == 2);
        Check("Colliding keys still retrievable", m.Get(0) == "a" && m.Get(8) == "b" && m.Get(16) == "c");
        m.Put(8, "B2");
        Check("Put on existing key overwrites", m.Get(8) == "B2" && m.Count == 3);
        Check("Remove from middle of chain works", m.Remove(8) && !m.ContainsKey(8) && m.ContainsKey(16));
        Check("Get on missing key throws", Throws(() => m.Get(999)));
        string dummy;
        Check("TryGet on missing key returns false", !m.TryGet(999, out dummy));
        CustomMap<string, int> big2 = new CustomMap<string, int>();
        for (int i = 0; i < 300; i++) big2.Put("K" + i, i);
        Check("Map resizes correctly (300 items)", big2.Count == 300 && big2.Get("K299") == 299);

        Console.WriteLine("== HOSPITAL SYSTEM ==");
        HospitalSystem h = new HospitalSystem();
        Check("Treat on empty ER returns null (no crash)", h.TreatNextEmergency() == null);
        Check("Invalid triage level rejected", Throws(() => h.RegisterPatient("Test", 20, "Pain", 9)));
        Check("Empty name rejected", Throws(() => h.RegisterPatient("  ", 20, "Pain", 3)));
        h.RegisterPatient("Low", 20, "Cold", 4);
        h.RegisterPatient("Mid", 40, "Fracture", 3);
        h.RegisterPatient("Top", 60, "Heart attack", 1);
        Check("ER treats Level 1 first", h.TreatNextEmergency().Name == "Top");
        Check("Outpatient goes to pharmacy line", h.CallNextOutpatient().Name == "Low" && h.PharmacyCount == 1);
        string undone;
        int before = h.LookupRecord("P-0003").EntryCount;
        h.UndoLastAction(out undone);
        h.UndoLastAction(out undone);
        Check("Undo removes the record entry", h.LookupRecord("P-0003").EntryCount == before - 1);
        h.UndoLastAction(out undone);
        Check("Undo on empty log is safe", !h.UndoLastAction(out undone));
        Check("Unknown patient lookup returns null", h.LookupRecord("P-9999") == null);
        Check("Duplicate license rejected", h.RegisterLicense("PRC-1") && !h.RegisterLicense("prc-1"));

        Console.WriteLine();
        Console.WriteLine("RESULT: " + _passed + " passed, " + _failed + " failed.");
    }
}
const { useEffect, useMemo, useState } = React;

function App() {
    const [medicines, setMedicines] = useState([]);
    const [sales, setSales] = useState([]);
    const [search, setSearch] = useState('');
    const [medicineForm, setMedicineForm] = useState({
        fullName: '',
        notes: '',
        expiryDate: '',
        quantity: 0,
        price: 0,
        brand: ''
    });
    const [saleForm, setSaleForm] = useState({ medicineId: '', quantitySold: 1 });
    const [status, setStatus] = useState({ type: '', message: '' });
    const [loading, setLoading] = useState(true);

    const loadData = async (searchTerm = '') => {
        setLoading(true);
        try {
            const [medicineResponse, salesResponse] = await Promise.all([
                fetch(`/api/medicines${searchTerm ? `?search=${encodeURIComponent(searchTerm)}` : ''}`),
                fetch('/api/sales')
            ]);

            const medicineData = await medicineResponse.json();
            const salesData = await salesResponse.json();
            setMedicines(medicineData);
            setSales(salesData);

            if (medicineData.length > 0 && !saleForm.medicineId) {
                setSaleForm(current => ({ ...current, medicineId: medicineData[0].id }));
            }
        } catch {
            setStatus({ type: 'error', message: 'Unable to load pharmacy data.' });
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadData();
    }, []);

    useEffect(() => {
        const handle = setTimeout(() => loadData(search), 250);
        return () => clearTimeout(handle);
    }, [search]);

    const lowInventoryCount = useMemo(() => medicines.filter(m => m.isLowStock).length, [medicines]);

    const handleMedicineSubmit = async (event) => {
        event.preventDefault();
        setStatus({ type: '', message: '' });

        const response = await fetch('/api/medicines', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                ...medicineForm,
                quantity: Number(medicineForm.quantity),
                price: Number(medicineForm.price)
            })
        });

        if (!response.ok) {
            const problem = await response.json();
            setStatus({ type: 'error', message: problem.detail || 'Unable to add medicine.' });
            return;
        }

        setMedicineForm({ fullName: '', notes: '', expiryDate: '', quantity: 0, price: 0, brand: '' });
        setStatus({ type: 'success', message: 'Medicine added successfully.' });
        await loadData(search);
    };

    const handleSaleSubmit = async (event) => {
        event.preventDefault();
        setStatus({ type: '', message: '' });

        const response = await fetch('/api/sales', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                medicineId: saleForm.medicineId,
                quantitySold: Number(saleForm.quantitySold)
            })
        });

        if (!response.ok) {
            const problem = await response.json();
            setStatus({ type: 'error', message: problem.detail || 'Unable to record sale.' });
            return;
        }

        setStatus({ type: 'success', message: 'Sale recorded successfully.' });
        setSaleForm(current => ({ ...current, quantitySold: 1 }));
        await loadData(search);
    };

    return (
        <main className="main-shell">
            <section className="hero">
                <span className="badge">ABC Pharmacy Inventory</span>
                <h1>Medicines, stock, and sales in one place.</h1>
                <p>Track medicines, highlight urgent expiry and low stock items, and record sales without leaving the dashboard.</p>
            </section>

            <div className="layout">
                <section className="card">
                    <div className="section-title">
                        <div>
                            <h2>Medicine Inventory</h2>
                            <div className="meta">{medicines.length} medicines, {lowInventoryCount} low-stock alerts</div>
                        </div>
                        <a className="badge" href="/swagger" target="_blank" rel="noreferrer">Swagger Docs</a>
                    </div>

                    <div className="toolbar">
                        <input
                            type="search"
                            placeholder="Search by medicine name"
                            value={search}
                            onChange={(event) => setSearch(event.target.value)}
                        />
                    </div>

                    <div className="table-wrap">
                        <table className="table">
                            <thead>
                                <tr>
                                    <th>Name</th>
                                    <th>Brand</th>
                                    <th>Expiry</th>
                                    <th>Qty</th>
                                    <th>Price</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody>
                                {medicines.map((medicine) => {
                                    const rowClass = medicine.isExpiringSoon ? 'row-expiry' : medicine.isLowStock ? 'row-stock' : '';
                                    const statusText = medicine.isExpiringSoon
                                        ? 'Expires in under 30 days'
                                        : medicine.isLowStock
                                            ? 'Low stock'
                                            : 'Healthy';

                                    return (
                                        <tr key={medicine.id} className={rowClass}>
                                            <td>{medicine.fullName}</td>
                                            <td>{medicine.brand}</td>
                                            <td>{medicine.expiryDate}</td>
                                            <td>{medicine.quantity}</td>
                                            <td>${medicine.price.toFixed(2)}</td>
                                            <td>{statusText}</td>
                                        </tr>
                                    );
                                })}
                            </tbody>
                        </table>
                    </div>
                </section>

                <section className="card">
                    <div className="section-title">
                        <h2>Add Medicine</h2>
                    </div>
                    <form className="form-grid" onSubmit={handleMedicineSubmit}>
                        <input placeholder="Full name" value={medicineForm.fullName} onChange={(e) => setMedicineForm({ ...medicineForm, fullName: e.target.value })} required />
                        <input placeholder="Brand" value={medicineForm.brand} onChange={(e) => setMedicineForm({ ...medicineForm, brand: e.target.value })} required />
                        <textarea placeholder="Notes" value={medicineForm.notes} onChange={(e) => setMedicineForm({ ...medicineForm, notes: e.target.value })} />
                        <input type="date" value={medicineForm.expiryDate} onChange={(e) => setMedicineForm({ ...medicineForm, expiryDate: e.target.value })} required />
                        <input type="number" min="0" placeholder="Quantity" value={medicineForm.quantity} onChange={(e) => setMedicineForm({ ...medicineForm, quantity: e.target.value })} required />
                        <input type="number" min="0" step="0.01" placeholder="Price" value={medicineForm.price} onChange={(e) => setMedicineForm({ ...medicineForm, price: e.target.value })} required />
                        <button type="submit">Add medicine</button>
                    </form>

                    <div className="section-title" style={{ marginTop: '24px' }}>
                        <h2>Record Sale</h2>
                    </div>
                    <form className="form-grid" onSubmit={handleSaleSubmit}>
                        <select value={saleForm.medicineId} onChange={(e) => setSaleForm({ ...saleForm, medicineId: e.target.value })} required>
                            {medicines.map((medicine) => (
                                <option key={medicine.id} value={medicine.id}>{medicine.fullName}</option>
                            ))}
                        </select>
                        <input type="number" min="1" placeholder="Quantity sold" value={saleForm.quantitySold} onChange={(e) => setSaleForm({ ...saleForm, quantitySold: e.target.value })} required />
                        <div className="actions">
                            <button type="submit">Record sale</button>
                            <button type="button" className="secondary" onClick={() => loadData(search)}>Refresh</button>
                        </div>
                    </form>

                    {status.message && <p className={status.type === 'error' ? 'error' : 'success'}>{status.message}</p>}
                </section>
            </div>

            <section className="card" style={{ marginTop: '20px' }}>
                <div className="section-title">
                    <h2>Recent Sales</h2>
                    <div className="meta">{loading ? 'Loading...' : `${sales.length} records`}</div>
                </div>
                <div className="sales-list">
                    {sales.map((sale) => (
                        <article key={sale.id} className="sale-item">
                            <strong>{sale.medicineName}</strong> ({sale.brand}) sold {sale.quantitySold} unit(s) for ${sale.totalAmount.toFixed(2)}
                            <div className="meta">{new Date(sale.soldAtUtc).toLocaleString()}</div>
                        </article>
                    ))}
                    {!sales.length && !loading && <div className="meta">No sales recorded yet.</div>}
                </div>
            </section>
        </main>
    );
}

ReactDOM.createRoot(document.getElementById('root')).render(<App />);

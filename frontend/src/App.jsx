import { useState, useEffect } from 'react';
import './index.css';

function App() {
  const [assets, setAssets] = useState([]);
  const [activeLoans, setActiveLoans] = useState([]);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedAsset, setSelectedAsset] = useState(null);
  const [borrowerName, setBorrowerName] = useState('');
  const [days, setDays] = useState(7);

  // We rely on relative paths if served by API, or localhost:8088 locally
  const apiUrl = window.location.port === "5173" || window.location.port === "3000" ? "http://localhost:8088/api" : "/api";

  const loadData = async () => {
    try {
      const [assetsRes, loansRes] = await Promise.all([
        fetch(`${apiUrl}/Assets`), // We don't have GetAll in AssetsController mapped! Wait, I must add it.
        fetch(`${apiUrl}/Loans/active`)
      ]);
      
      // Let's implement fallback: If /Assets doesn't exist, we'll quickly update API later.
      if (assetsRes.ok) {
        setAssets(await assetsRes.json());
      }
      if (loansRes.ok) {
        setActiveLoans(await loansRes.json());
      }
    } catch (e) {
      console.error(e);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleBorrowClick = (asset) => {
    setSelectedAsset(asset);
    setIsModalOpen(true);
  };

  const submitBorrow = async () => {
    if (!borrowerName) return alert("Prosím vyplňte meno vypožičiavateľa.");

    const dueDate = new Date();
    dueDate.setDate(dueDate.getDate() + parseInt(days));

    const payload = {
      assetId: selectedAsset.id,
      borrowerName,
      dueDate: dueDate.toISOString()
    };

    try {
      const res = await fetch(`${apiUrl}/Loans/checkout`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
      });

      if (res.ok) {
        setIsModalOpen(false);
        setBorrowerName('');
        await loadData();
      } else {
        const err = await res.json();
        alert(`Chyba: ${err.message}`);
      }
    } catch (e) {
      console.error(e);
    }
  };

  const returnAsset = async (assetId) => {
    // Find the loan id for this asset
    const loan = activeLoans.find(l => l.assetId === assetId);
    if (!loan) return alert("Výpožička nebola nájdená.");

    try {
      const res = await fetch(`${apiUrl}/Loans/${loan.loanId}/return`, {
        method: 'POST'
      });
      
      if (res.ok) {
        await loadData();
      } else {
        const err = await res.json();
        alert(`Chyba: ${err.message}`);
      }
    } catch (e) {
      console.error(e);
    }
  };

  return (
    <>
      <h1>🧰 Výpožičný Systém UI</h1>
      
      <div className="grid">
        {assets.map(asset => (
          <div className="asset-card" key={asset.id}>
            <div>
              <span className={`status-badge status-${asset.status}`}>
                {asset.status === 'Free' ? '🟢 Voľný' : '🔴 Vypožičaný'}
              </span>
              <h3 className="asset-title">{asset.name}</h3>
              <p className="asset-desc">{asset.description}</p>
            </div>
            
            {asset.status === 'Free' ? (
              <button 
                className="btn-primary"
                onClick={() => handleBorrowClick(asset)}
              >
                Požičať si zariadenie
              </button>
            ) : (
              <button 
                className="btn-danger"
                onClick={() => returnAsset(asset.id)}
              >
                Vrátiť zariadenie
              </button>
            )}
          </div>
        ))}
        {assets.length === 0 && <p style={{textAlign:"center"}}>Načítavam zariadenia...</p>}
      </div>

      {isModalOpen && (
        <div className="modal-overlay">
          <div className="modal">
            <h2>Požičať {selectedAsset?.name}</h2>
            <div className="form-group">
              <label>Vaše meno (Komu sa požičiava)</label>
              <input 
                type="text" 
                value={borrowerName}
                onChange={e => setBorrowerName(e.target.value)}
                placeholder="Napr. Janko Hrasko"
              />
            </div>
            <div className="form-group">
              <label>Na koľko dní?</label>
              <input 
                type="number" 
                value={days}
                onChange={e => setDays(e.target.value)}
                min="1" max="30"
              />
            </div>
            <div className="form-actions">
              <button className="btn-outline" onClick={() => setIsModalOpen(false)}>Zrušiť</button>
              <button className="btn-primary" onClick={submitBorrow}>Potvrdiť Výpožičku</button>
            </div>
          </div>
        </div>
      )}
    </>
  );
}

export default App;

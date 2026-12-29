
import { useEffect, useState } from 'react'
import api from '../api'

function StaffRequests() {
  const [requests, setRequests] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const getRequests = async () => {
    try {
      const response = await api.get('/requests?pageNumber=1&pageSize=50')
      setRequests(response.data.items || [])
      setError('')
    } catch (error) {
      console.error(error)
      setError('Talepler yüklenemedi.')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    getRequests()
  }, [])

  const updateStatus = async (id, newStatus) => {
    try {
      const response = await api.put(`/requests/${id}`, null, {
        params: { newStatus }
      })

      setRequests((oldRequests) =>
        oldRequests.map((request) =>
          request.id === id ? response.data : request
        )
      )

      alert('Talep durumu başarıyla güncellendi.')
    } catch (error) {
      console.error(error)
      alert('Durum güncellenemedi.')
    }
  }

  if (loading) {
    return <p>Talepler yükleniyor...</p>
  }

  return (
    <div>
      <h2>Misafir Talepleri</h2>

      {error && <p>{error}</p>}

      {requests.length === 0 && !error && (
        <p>Henüz talep bulunmuyor.</p>
      )}

      {requests.map((request) => (
        <div key={request.id} className="login-card">
          <h3>{request.requestType}</h3>

          <p><strong>Misafir:</strong> {request.guestName}</p>
          <p><strong>Oda:</strong> {request.roomNumber}</p>
          <p><strong>Açıklama:</strong> {request.description}</p>
          <p><strong>Mevcut Durum:</strong> {request.status}</p>

          <label>Talep Durumunu Değiştir</label>

          <select
            value={request.status}
            onChange={(e) => updateStatus(request.id, e.target.value)}
          >
            <option value="Beklemede">Beklemede</option>
            <option value="İşlem devam ediyor">İşlem devam ediyor</option>
            <option value="Tamamlandı">Tamamlandı</option>
          </select>
        </div>
      ))}
    </div>
  )
}

export default StaffRequests

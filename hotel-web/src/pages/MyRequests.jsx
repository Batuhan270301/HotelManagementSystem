
import { useEffect, useState } from 'react'
import { HubConnectionBuilder } from '@microsoft/signalr'
import api from '../api'

function MyRequests({ onBack }) {
  const [requests, setRequests] = useState([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    let connection
    let cancelled = false

    const getRequests = async () => {
      try {
        const response = await api.get('/guests/me/requests')

        if (cancelled) return

        setRequests(response.data)

        if (response.data.length > 0) {
          connection = new HubConnectionBuilder()
            .withUrl('http://localhost:5081/requestHub', {
              accessTokenFactory: () => localStorage.getItem('token')
            })
            .withAutomaticReconnect()
            .build()

          connection.on('ReceiveStatusUpdate', (updatedRequest) => {
            setRequests((oldRequests) =>
              oldRequests.map((request) =>
                request.id === updatedRequest.id
                  ? { ...request, status: updatedRequest.status }
                  : request
              )
            )
          })

          await connection.start()

          if (cancelled) {
            await connection.stop()
            return
          }

          for (const request of response.data) {
            await connection.invoke('JoinRequestGroup', request.id)
          }
        }
      } catch (error) {
        console.error(error)
        alert('Talepler yüklenemedi veya canlı bağlantı kurulamadı.')
      } finally {
        if (!cancelled) {
          setLoading(false)
        }
      }
    }

    getRequests()

    return () => {
      cancelled = true

      if (connection) {
        connection.stop()
      }
    }
  }, [])

  return (
    <div className="page">
      <div className="login-card">

        <h1>Taleplerim</h1>
        <p className="subtitle">
          Oluşturduğunuz taleplerin durumunu takip edin.
        </p>

        {loading ? (
          <p>Yükleniyor...</p>
        ) : requests.length === 0 ? (
          <p>Henüz oluşturulmuş bir talebiniz bulunmuyor.</p>
        ) : (
          <div className="requests-list">
            {requests.map((request) => (
              <div className="request-item" key={request.id}>
                <h3>{request.requestType}</h3>

                <p>{request.description}</p>

                <p>
                  <strong>Durum:</strong> {request.status}
                </p>

                <p>
                  <strong>Talep No:</strong> {request.id}
                </p>
              </div>
            ))}
          </div>
        )}

        <button
          className="submit-button"
          onClick={onBack}
        >
          Geri Dön
        </button>

      </div>
    </div>
  )
}

export default MyRequests

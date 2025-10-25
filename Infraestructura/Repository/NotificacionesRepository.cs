using Dominio.Entities;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Interfaces;

namespace Infraestructura.Repository
{
    public class NotificacionesRepository : GenericRepository<Notificaciones>, INotificacionesRepository
    {
        public NotificacionesRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Notificaciones>> GetByUsuarioAsync(Guid usuarioId)
            => await _context.Notificaciones
                .Where(n => n.UsuarioId == usuarioId)
        .OrderByDescending(n => n.FechaCreacion)
        .ToListAsync();

        public async Task<IEnumerable<Notificaciones>> GetNoLeidasAsync(Guid usuarioId)
            => await _context.Notificaciones
                .Where(n => n.UsuarioId == usuarioId && !n.Leida)
                .ToListAsync();

        public async Task MarkAsReadAsync(Guid notificationId)
        {
            var notificacion = await _context.Notificaciones.FindAsync(notificationId);
            if (notificacion != null)
            {
                notificacion.Leida = true;
                _context.Notificaciones.Update(notificacion);
                await _context.SaveChangesAsync();
            }
        }
    }
}

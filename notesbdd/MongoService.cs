using MongoDB.Driver;
using MongoDB.Bson;
using System.Collections.Generic;

namespace notesbdd
{

    public class MongoService
    {
        private readonly IMongoCollection<Nota> _notas;

        public MongoService()
        {
            var client = new MongoClient("mongodb+srv://notasUser:1011Anaya@cluster0.sv9sjsh.mongodb.net/?appName=Cluster0");
            var database = client.GetDatabase("notesdb");
            _notas = database.GetCollection<Nota>("notas");
        }

        public List<Nota> ObtenerTodas()
        {
            return _notas.Find(n => true).ToList();
        }

        public void Agregar(Nota nota)
        {
            _notas.InsertOne(nota);
        }

        public void Actualizar(string id, Nota nota)
        {
            _notas.ReplaceOne(n => n.Id == id, nota);
        }

        public void Eliminar(string id)
        {
            _notas.DeleteOne(n => n.Id == id);
        }

        public List<Nota> BuscarPorTitulo(string titulo)
        {
            return _notas.Find(n => n.Titulo.ToLower().Contains(titulo.ToLower())).ToList();
        }
    }
}

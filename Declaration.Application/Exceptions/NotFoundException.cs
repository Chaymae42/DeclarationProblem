namespace Declaration.Application.Exceptions
{
    // On déclare que notre exception personnalisée est une sorte d'Exception.
    // C'est ce qu'on appelle l'héritage.
    public class NotFoundException : Exception
    {
        // Un constructeur qui nous permet de construire un message d'erreur standard et propre.
        // Par exemple, si on l'appelle avec : throw new NotFoundException("DefectType", 123);
        // Le message sera : "Entity "DefectType" (123) was not found."
        public NotFoundException(string name, object key)
            : base($"Entity \"{name}\" ({key}) was not found.")
        {
        }
    }
}
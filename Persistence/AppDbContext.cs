using System;//Προσθέτει υποστήριξη για βασικούς τύπους δεδομένων και λειτουργίες του .NET, όπως string, int, DateTime, κ.λπ.
using System.Diagnostics;//Προσθέτει υποστήριξη για debugging, logging, performance tracking, κ.λπ. Στον συγκεκριμένο κώδικα, δεν χρησιμοποιείται ακόμα κάτι από αυτό.
using Domain;
using Microsoft.EntityFrameworkCore;
//Εισάγει το namespace που είναι απαραίτητο για να χρησιμοποιήσεις το Entity Framework Core. Περιέχει την DbContext, DbSet, και άλλα εργαλεία ORM.
namespace Persistence;//Ορίζει τον χώρο ονομάτων (namespace) στον οποίο ανήκει η κλάση AppDbContext. Αυτό βοηθά στη λογική οργάνωση του κώδικα και στην αποφυγή συγκρούσεων ονομάτων.

public class AppDbContext(DbContextOptions options) : DbContext(options)//Αυτή είναι η βασική κλάση του context της βάσης δεδομένων. Κληρονομεί από την DbContext, που είναι η κύρια κλάση του Entity Framework για την επικοινωνία με τη βάση δεδομένων.
{
    public required DbSet<MyActivity> Activities { get; set; }
    /*Αυτό δηλώνει ένα DbSet που αντιστοιχεί σε έναν πίνακα της βάσης δεδομένων. Κάθε DbSet<T> αντιπροσωπεύει έναν πίνακα, όπου T είναι μια οντότητα (entity class). Εδώ:

Activity: Είναι το μοντέλο (entity class) που αντιστοιχεί σε έναν πίνακα.

Activities: Είναι το όνομα της ιδιότητας (property), το οποίο θα γίνει το όνομα του πίνακα στη βάση δεδομένων (εκτός αν αλλαχθεί με configuration).*/
}

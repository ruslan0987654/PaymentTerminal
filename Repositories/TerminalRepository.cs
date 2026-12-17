using Npgsql;
using PaymentTerminal.Data;
using PaymentTerminal.Models;
using System.Security.Cryptography;
namespace PaymentTerminal.Repositories;
public record User(long Id,string First,string Last,string Phone,string Email);
public record Card(long Id,string Number,decimal Balance,bool Active,DateTime Expires) { public override string ToString()=>Number[..4]+" **** **** "+Number[^4..]+$"  |  {Balance:0.00} AZN"; }
public record Service(long Id,string Name,string Type,decimal Rate,decimal Fixed) { public override string ToString()=>Name; }
public static class TerminalRepository {
 static NpgsqlConnection Open(){var c=DatabaseConnection.Create();c.Open();return c;}
 static NpgsqlCommand Cmd(NpgsqlConnection c,NpgsqlTransaction? t,string sql,params object[] args){var q=new NpgsqlCommand(sql,c,t);for(int i=0;i<args.Length;i++)q.Parameters.AddWithValue("p"+i,args[i]);return q;}
 static object? Scalar(NpgsqlConnection c,NpgsqlTransaction? t,string sql,params object[] args){using var q=Cmd(c,t,sql,args);return q.ExecuteScalar();}
 static void Exec(NpgsqlConnection c,NpgsqlTransaction? t,string sql,params object[] args){using var q=Cmd(c,t,sql,args);q.ExecuteNonQuery();}
 static string Hash(string password,byte[] salt)=>Convert.ToBase64String(salt)+"."+Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(password,salt,210000,HashAlgorithmName.SHA256,32));
 public static void Register(string first,string last,string phone,string email,string password){if(first.Trim()==""||last.Trim()==""||!System.Text.RegularExpressions.Regex.IsMatch(phone,@"^0\d{9}$")||!System.Text.RegularExpressions.Regex.IsMatch(email,@"^[^\s@]+@[^\s@]+\.[^\s@]+$")||password.Length<8)throw new InvalidOperationException("Məlumatları yoxlayın. Şifrə minimum 8 simvol.");using var c=Open();Exec(c,null,"INSERT INTO users(first_name,last_name,phone,email,password_hash) VALUES(@p0,@p1,@p2,@p3,@p4)",first.Trim(),last.Trim(),phone,email.Trim().ToLowerInvariant(),Hash(password,RandomNumberGenerator.GetBytes(16)));}
 public static User Login(string email,string password){using var c=Open();using var q=Cmd(c,null,"SELECT user_id,first_name,last_name,phone,email,password_hash FROM users WHERE email=@p0",email.Trim().ToLowerInvariant());using var r=q.ExecuteReader();if(r.Read()){var hash=r.GetString(5);var actual=Hash(password,Convert.FromBase64String(hash.Split('.')[0]));if(CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(hash),System.Text.Encoding.UTF8.GetBytes(actual)))return new(r.GetInt64(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetString(4));}throw new InvalidOperationException("Email və ya şifrə yanlışdır.");}
 public static List<Card> Cards(User u){using var c=Open();using var q=Cmd(c,null,"SELECT card_id,card_number,balance,is_active,expires FROM bank_cards WHERE user_id=@p0 ORDER BY card_id",u.Id);using var r=q.ExecuteReader();var list=new List<Card>();while(r.Read())list.Add(new(r.GetInt64(0),r.GetString(1),r.GetDecimal(2),r.GetBoolean(3),r.GetDateTime(4)));return list;}
 public static void AddCard(User u,string number,DateTime expires){if(!System.Text.RegularExpressions.Regex.IsMatch(number,@"^\d{16}$")||expires.Date<DateTime.Today)throw new InvalidOperationException("Test kartı və tarix düzgün deyil.");using var c=Open();Exec(c,null,"INSERT INTO bank_cards(user_id,card_number,expires) VALUES(@p0,@p1,@p2)",u.Id,number,DateOnly.FromDateTime(expires));}
 public static void Toggle(User u,Card card){using var c=Open();Exec(c,null,"UPDATE bank_cards SET is_active=NOT is_active WHERE card_id=@p0 AND user_id=@p1",card.Id,u.Id);}
 public static List<Service> Services(string category){using var c=Open();using var q=Cmd(c,null,"SELECT s.service_id,s.service_name,s.service_type,COALESCE(f.rate,0),COALESCE(f.fixed_amount,0) FROM services s JOIN categories a USING(category_id) LEFT JOIN service_fees f USING(service_id) WHERE a.category_code=@p0 AND s.is_active",category);using var r=q.ExecuteReader();var list=new List<Service>();while(r.Read())list.Add(new(r.GetInt64(0),r.GetString(1),r.GetString(2),r.GetDecimal(3),r.GetDecimal(4)));return list;}
 // Newly entered subscriber identifiers belong only to this educational simulator.
 // The balance is assigned once. Looking up an existing account must never reset its debt.
 private const decimal InitialTestDebt = 100.00m;

 public static string Lookup(Service s, string target)
 {
     using var c = Open();
     return Lookup(c, null, s, target.Trim());
 }

 private static string Lookup(NpgsqlConnection c, NpgsqlTransaction? t, Service s, string target)
 {
     if (s.Type == "CARD_TRANSFER")
     {
         // A bank transfer still requires an existing, active test card.
         if (!System.Text.RegularExpressions.Regex.IsMatch(target, @"^[0-9]{16}$"))
             throw new InvalidOperationException("16 rəqəmli test kartı daxil edin.");
         return (string?)Scalar(c, t,
             "SELECT left(first_name,1)||'. '||left(last_name,1)||'.' FROM bank_cards JOIN users USING(user_id) WHERE card_number=@p0 AND is_active AND expires>=CURRENT_DATE",
             target) ?? throw new InvalidOperationException("Kart tapılmadı.");
     }

     if (s.Type == "CARD_TOPUP")
         throw new InvalidOperationException("Kart artırılması üçün öz test kartınızı seçin.");

     bool mobile = s.Type.StartsWith("MOBILE_", StringComparison.Ordinal);
     if (mobile)
     {
         // Keep operator-specific Azerbaijani test-number validation.
         if (!System.Text.RegularExpressions.Regex.IsMatch(target, @"^0[0-9]{9}$") ||
             Scalar(c, t,
                 "SELECT 1 FROM operator_prefixes JOIN operators USING(operator_id) WHERE upper(operator_name)=@p0 AND prefix=@p1 AND operators.is_active",
                 s.Type[7..], target[..3]) == null)
             throw new InvalidOperationException("Operator və nömrə uyğun deyil.");
     }
     else
     {
         // Numeric identifiers and existing seed-style identifiers are both valid.
         // The 50-character limit matches service_accounts.account_number.
         if (!System.Text.RegularExpressions.Regex.IsMatch(target, @"^[A-Za-z0-9][A-Za-z0-9_-]{0,49}$"))
             throw new InvalidOperationException("1–50 simvolluq düzgün abunəçi kodu daxil edin (hərf, rəqəm, - və _).");
     }

     // UNIQUE(service_id, account_number) prevents duplicates, even when two
     // terminal sessions look up the same new identifier at the same time.
     // The account is not linked to the payer, since anyone can pay a test account.
     // An existing (even inactive) account is not overwritten or reactivated.
     Exec(c, t,
         "INSERT INTO service_accounts(service_id,account_number,account_holder,debt) " +
         "SELECT @p0,@p1,@p2,@p3 WHERE EXISTS (SELECT 1 FROM services WHERE service_id=@p0 AND is_active) " +
         "ON CONFLICT(service_id,account_number) DO NOTHING",
         s.Id, target, mobile ? "Test mobil abunəçi (simulyasiya)" : "Test abunəçi (simulyasiya)",
         mobile ? 0m : InitialTestDebt);

     var result = Scalar(c, t,
         "SELECT COALESCE(a.account_holder,'Abunəçi')||' | Borc: '||a.debt||' AZN' " +
         "FROM service_accounts a JOIN services s ON s.service_id=a.service_id " +
         "WHERE a.service_id=@p0 AND a.account_number=@p1 AND a.is_active AND s.is_active",
         s.Id, target) as string;

     if (result is null)
         throw new InvalidOperationException("Abunəçi və ya xidmət aktiv deyil.");

     // Mobile is prepaid in the existing model: no artificial debt or separate
     // mobile balance. The identifier is stored and payments appear in history.
     return mobile ? "Mobil nömrə təsdiqləndi (test)" : result;
 }

 public static ReceiptInfo Pay(User u,Card card,Service s,string target,decimal amount,string method,string reference){if(amount<=0||amount>100000||decimal.Round(amount,2)!=amount)throw new InvalidOperationException("Məbləğ düzgün deyil.");bool top=s.Type=="CARD_TOPUP", transfer=s.Type=="CARD_TRANSFER", mobile=s.Type.StartsWith("MOBILE_");target=target.Trim();decimal fee=top||transfer?0:decimal.Round(amount*s.Rate+s.Fixed,2,MidpointRounding.AwayFromZero);using var c=Open();using var t=c.BeginTransaction();if(!top)Lookup(c,t,s,target);long receiver=0,receiverUser=0; if(transfer){receiver=(long?)Scalar(c,t,"SELECT card_id FROM bank_cards WHERE card_number=@p0",target)??0;if(receiver==0||receiver==card.Id)throw new InvalidOperationException("Qəbul edən kart düzgün deyil.");}Exec(c,t,"SELECT card_id FROM bank_cards WHERE card_id IN (@p0,@p1) ORDER BY card_id FOR UPDATE",card.Id,receiver);var balance=Scalar(c,t,"SELECT balance FROM bank_cards WHERE card_id=@p0 AND user_id=@p1 AND is_active AND expires>=CURRENT_DATE",card.Id,u.Id);if(balance is not decimal b)throw new InvalidOperationException("Kart aktiv deyil və ya sizə aid deyil.");if(top){if(method=="Terminal balansı"){var tb=(decimal?)Scalar(c,t,"SELECT balance FROM terminal_balance ORDER BY terminal_balance_id LIMIT 1 FOR UPDATE")??0;if(tb<amount)throw new InvalidOperationException("Terminal balansı kifayət etmir.");Exec(c,t,"UPDATE terminal_balance SET balance=balance-@p0 WHERE terminal_balance_id=(SELECT min(terminal_balance_id) FROM terminal_balance)",amount);}Exec(c,t,"UPDATE bank_cards SET balance=balance+@p0 WHERE card_id=@p1",amount,card.Id);}else{if(b<amount+fee)throw new InvalidOperationException("Balans kifayət etmir.");if(transfer){receiverUser=(long?)Scalar(c,t,"SELECT user_id FROM bank_cards WHERE card_id=@p0 AND is_active AND expires>=CURRENT_DATE",receiver)??0;if(receiverUser==0)throw new InvalidOperationException("Qəbul edən kart aktiv deyil.");Exec(c,t,"UPDATE bank_cards SET balance=balance+@p0 WHERE card_id=@p1",amount,receiver);}else if(!mobile){var debt=Scalar(c,t,"SELECT debt FROM service_accounts WHERE service_id=@p0 AND account_number=@p1 AND is_active FOR UPDATE",s.Id,target);if(debt is not decimal d||amount>d)throw new InvalidOperationException("Məbləğ borcdan çoxdur və ya hesab yoxdur.");Exec(c,t,"UPDATE service_accounts SET debt=debt-@p0,updated_at=now() WHERE service_id=@p1 AND account_number=@p2",amount,s.Id,target);}else{var account=Scalar(c,t,"SELECT account_id FROM service_accounts WHERE service_id=@p0 AND account_number=@p1 AND is_active FOR UPDATE",s.Id,target);if(account is not long)throw new InvalidOperationException("Mobil test hesabı aktiv deyil.");Exec(c,t,"UPDATE service_accounts SET updated_at=now() WHERE service_id=@p0 AND account_number=@p1",s.Id,target);}Exec(c,t,"UPDATE bank_cards SET balance=balance-@p0 WHERE card_id=@p1",amount+fee,card.Id);}
 string masked=top?card.Number[..4]+" **** **** "+card.Number[^4..]:transfer?target[..4]+" **** **** "+target[^4..]:target;long id=(long)Scalar(c,t,"INSERT INTO transactions(service_id,user_id,receiver_user_id,amount,commission,total_amount,status,transaction_reference,payment_method,source_reference,target_reference) VALUES(@p0,@p1,NULLIF(@p2,0),@p3,@p4,@p5,'SUCCESS',@p6,@p7,@p8,@p9) RETURNING transaction_id",s.Id,u.Id,receiverUser,amount,fee,amount+fee,reference,top?method:"Kart",card.Number[..4]+" **** **** "+card.Number[^4..],masked)!;Exec(c,t,"INSERT INTO transaction_details VALUES(@p0,@p1,NULLIF(@p2,0))",id,card.Id,receiver);if(top&&method=="Nağd pul")Exec(c,t,"INSERT INTO cash_deposits(transaction_id,received_amount) VALUES(@p0,@p1)",id,amount);t.Commit();return new(reference,s.Name,amount,fee,amount+fee,masked,DateTime.Now);}
 public static System.Data.DataTable History(User u){using var c=Open();using var q=Cmd(c,null,"SELECT transaction_reference AS \"Referans\",service_name AS \"Xidmət\",created_at AS \"Tarix\",amount AS \"Məbləğ\",commission AS \"Komissiya\",source_reference AS \"Kart\",target_reference AS \"Təyinat\",status AS \"Status\" FROM transactions JOIN services USING(service_id) WHERE user_id=@p0 OR receiver_user_id=@p0 ORDER BY created_at DESC",u.Id);using var r=q.ExecuteReader();var table=new System.Data.DataTable();table.Load(r);return table;}
}

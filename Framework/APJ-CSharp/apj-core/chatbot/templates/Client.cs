using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using ClassMAPTable = bean.ClassMAPTable;
using BeanChamp = bean.Champ;

namespace chatbot.templates
{
    public class Client : ClassMAPTable
    {
  string id;
  public Client() {
    setNomTable("client");
  } string nom; int age; public override string getTuppleID() {
    return this.id;
  } public override string getAttributIDName() {
    return "id";
  }
    }
}

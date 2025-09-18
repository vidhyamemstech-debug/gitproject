using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace AutoUpdate
{
    public partial class FormTerms : Form
    {
        public FormTerms()
        {
            InitializeComponent();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void bntNo_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
        }

        private void FormTerms_Load(object sender, EventArgs e)
        {
            var path = Assembly.GetExecutingAssembly().Location + "/../Terms.cfg";
            if (!File.Exists(path))
            {
                textBox1.Text =
@"TERMS AND CONDITIONS FOR USE, REPRODUCTION, AND DISTRIBUTION

   1. Definitions.

      'License' shall mean the terms and conditions for use, reproduction,
      and distribution as defined by Sections 1 through 9 of this document.

      'Licensor' shall mean the copyright owner or entity authorized by
      the copyright owner that is granting the License.

      'Legal Entity' shall mean the union of the acting entity and all
      other entities that control, are controlled by, or are under common
      control with that entity.For the purposes of this definition,
      'control' means(i) the power, direct or indirect, to cause the
      direction or management of such entity, whether by contract or
      otherwise, or(ii) ownership of fifty percent(50 %) or more of the
      outstanding shares, or (iii) beneficial ownership of such entity.

      'You'(or 'Your') shall mean an individual or Legal Entity
     exercising permissions granted by this License.

      'Contributor' shall mean Licensor and any individual or Legal Entity
      on behalf of whom a Contribution has been received by Licensor and
      subsequently incorporated within the Work.

   2.Grant of Copyright License.Subject to the terms and conditions of
      this License, each Contributor hereby grants to You a perpetual,
      worldwide, non - exclusive, no - charge, royalty - free, irrevocable
      copyright license to reproduce, prepare Derivative Works of,
      publicly display, publicly perform, sublicense, and distribute the
      Work and such Derivative Works in Source or Object form.

   3.Grant of Patent License.Subject to the terms and conditions of
      this License, each Contributor hereby grants to You a perpetual,
      worldwide, non - exclusive, no - charge, royalty - free, irrevocable
      (except as stated in this section) patent license to make, have made,
      use, offer to sell, sell, import, and otherwise transfer the Work,
      where such license applies only to those patent claims licensable
      by such Contributor that are necessarily infringed by their
      Contribution(s) alone or by combination of their Contribution(s)
      with the Work to which such Contribution(s) was submitted.If You
      institute patent litigation against any entity(including a
      cross - claim or counterclaim in a lawsuit) alleging that the Work
      or a Contribution incorporated within the Work constitutes direct
      or contributory patent infringement, then any patent licenses
      granted to You under this License for that Work shall terminate
      as of the date such litigation is filed.

   4.For Licensing purpose, this application will collect some details from
      this computer, such as MAC address, harddisk number, motherboard
      serial number etc.. to tie the license to this computer.

   END OF TERMS AND CONDITIONS
";
            }
            else textBox1.Text = File.ReadAllText(path);
            textBox1.SelectionStart = 0;
            textBox1.SelectionLength = 0;
        }
    }
}

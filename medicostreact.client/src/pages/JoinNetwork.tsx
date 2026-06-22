import { useState } from "react";
import { Home } from "lucide-react";

const countries = [
  "Afghanistan", "Aland Islands", "Albania", "Algeria", "Andorra", "Angola", "Anguilla", "Antarctica", "Antigua And Barbuda", "Argentina", "Armenia", "Aruba", "Australia", "Austria", "Azerbaijan", "Bahamas", "Bahrain", "Bangladesh", "Barbados", "Belarus", "Belgium", "Belize", "Benin", "Bermuda", "Bhutan", "Bolivia", "Bosnia and Herzegovina", "Botswana", "Bouvet Island", "Brazil", "British Indian Ocean Territory", "Brunei", "Bulgaria", "Burkina Faso", "Burundi", "Cambodia", "Cameroon", "Canada", "Cape Verde", "Cayman Islands", "Central African Republic", "Chad", "Chile", "China", "Christmas Island", "Cocos (Keeling) Islands", "Colombia", "Comoros", "Congo", "Cook Islands", "Costa Rica", "Ivory Coast", "Croatia", "Cuba", "Cyprus", "Czech Republic", "Denmark", "Djibouti", "Dominica", "Dominican Republic", "Timor-Leste", "Ecuador", "Egypt", "El Salvador", "Equatorial Guinea", "Eritrea", "Estonia", "Ethiopia", "Falkland Islands", "Faroe Islands", "Fiji Islands", "Finland", "France", "French Polynesia", "French Southern Territories", "Gabon", "Gambia The", "Georgia", "Germany", "Ghana", "Gibraltar", "Greece", "Greenland", "Grenada", "Guadeloupe", "Guam", "Guatemala", "Guernsey", "Guinea", "Guinea-Bissau", "Guyana", "Haiti", "Heard Island and McDonald Islands", "Honduras", "Hong Kong S.A.R.", "Hungary", "Iceland", "India", "Indonesia", "Iran", "Iraq", "Ireland", "Israel", "Italy", "Jamaica", "Japan", "Jersey", "Jordan", "Kazakhstan", "Kenya", "Kiribati", "North Korea", "South Korea", "Kosovo", "Kuwait", "Kyrgyzstan", "Laos", "Latvia", "Lebanon", "Lesotho", "Liberia", "Libya", "Liechtenstein", "Lithuania", "Luxembourg", "Macau S.A.R.", "Macedonia", "Madagascar", "Malawi", "Malaysia", "Maldives", "Mali", "Malta", "Man (Isle of)", "Marshall Islands", "Martinique", "Mauritania", "Mauritius", "Mayotte", "Mexico", "Micronesia", "Moldova", "Monaco", "Mongolia", "Montenegro", "Montserrat", "Morocco", "Mozambique", "Myanmar", "Namibia", "Nauru", "Nepal", "Netherlands Antilles", "Netherlands", "New Caledonia", "New Zealand", "Nicaragua", "Niger", "Nigeria", "Niue", "Norfolk Island", "Northern Mariana Islands", "Norway", "Oman", "Pakistan", "Palau", "Palestinian Territory Occupied", "Panama", "Papua new Guinea", "Paraguay", "Peru", "Philippines", "Pitcairn Island", "Poland", "Portugal", "Puerto Rico", "Qatar", "Réunion", "Romania", "Russia", "Rwanda", "Saint Helena", "Saint Kitts And Nevis", "Saint Lucia", "Saint Pierre and Miquelon", "Saint Vincent And The Grenadines", "Saint-Barthelemy", "Saint-Martin (French part)", "Samoa", "San Marino", "Sao Tome and Principe", "Saudi Arabia", "Senegal", "Serbia", "Seychelles", "Sierra Leone", "Singapore", "Slovakia", "Slovenia", "Solomon Islands", "Somalia", "South Africa", "South Georgia and the South Sandwich Islands", "South Sudan", "Spain", "Sri Lanka", "Sudan", "Suriname", "Svalbard And Jan Mayen Islands", "Swaziland", "Sweden", "Switzerland", "Syria", "Taiwan", "Tajikistan", "Tanzania", "Thailand", "Togo", "Tokelau", "Tonga", "Trinidad And Tobago", "Tunisia", "Turkey", "Turkmenistan", "Turks And Caicos Islands", "Tuvalu", "Uganda", "Ukraine", "United Arab Emirates", "United Kingdom", "United States", "United States Minor Outlying Islands", "Uruguay", "Uzbekistan", "Vanuatu", "Vatican City State (Holy See)", "Venezuela", "Vietnam", "Virgin Islands (British)", "Virgin Islands (US)", "Wallis And Futuna", "Western Sahara", "Yemen", "Zambia", "Zimbabwe"
];

const roles = ["Hospital", "Clinical Lab", "Diagnostic Centre", "Doctor with Own Clinic", "Treatment Cost Packages", "Ambulance", "Health Care At Home", "Hospice", "Health Insurance", "Free Treatment / Health Services", "Doctor E-Consult"];

const Register = () => {
  const [formData, setFormData] = useState({ 
    fullName: "", email: "", phone: "", country: "", password: "", 
    confirmPassword: "", state: "", city: "", zipCode: "", address: "", 
    hasFranchise: "", role: "" 
  });

  const handleChange = (e: any) => setFormData({ ...formData, [e.target.name]: e.target.value });

  // Helper for consistent labels
  const FormField = ({ label, children }: { label: string; children: React.ReactNode }) => (
    <div className="flex flex-col gap-1.5">
      <label className="text-sm font-semibold text-gray-700 ml-1">{label}</label>
      {children}
    </div>
  );

  return (
    <div className="min-h-screen bg-gray-50 pb-12">
      {/* Hero Section */}
      <div className="relative w-full h-[300px] flex items-center justify-center overflow-hidden">
        <img src="https://images.pexels.com/photos/4098151/pexels-photo-4098151.jpeg" className="absolute inset-0 w-full h-full object-cover" />
        <div className="absolute inset-0 bg-black/60" />
        <div className="relative z-10 text-center text-white px-4">
          <div className="flex items-center justify-center gap-2 text-sm mb-2 opacity-80"><Home size={16} /> / Registration Form</div>
          <h1 className="text-4xl font-bold mb-2">Registration Form</h1>
        </div>
      </div>

      {/* Form Card */}
      <div className="w-full mx-auto bg-white p-8 rounded-3xl shadow-xl border border-gray-100 relative z-20">
        <form className="space-y-6">
          <h2 className="text-xl font-bold text-gray-800 border-b pb-4">Common Information</h2>
          
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <FormField label="Full Name / Facility Name">
              <input name="fullName" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
            <FormField label="Email Address">
              <input name="email" type="email" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
            <FormField label="Mobile Number">
              <input name="phone" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
            <FormField label="Country">
              <select name="country" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none">
                <option value="">Select Country</option>
                {countries.map(c => <option key={c} value={c}>{c}</option>)}
              </select>
            </FormField>
            <FormField label="Password">
              <input name="password" type="password" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
            <FormField label="Confirm Password">
              <input name="confirmPassword" type="password" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <FormField label="State">
              <input name="state" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
            <FormField label="City">
              <input name="city" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
            <FormField label="ZIP Code">
              <input name="zipCode" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none" />
            </FormField>
          </div>

          <FormField label="Full Address">
            <textarea name="address" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 h-24 outline-none"></textarea>
          </FormField>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <FormField label="Do You Have a Franchise?">
              <select name="hasFranchise" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none">
                <option value="">-- Select --</option>
                <option value="Yes">Yes</option>
                <option value="No">No</option>
              </select>
            </FormField>
            <FormField label="Select Role">
              <select name="role" onChange={handleChange} className="w-full p-3 rounded-xl border border-gray-300 outline-none">
                <option value="">-- Select Role --</option>
                {roles.map(r => <option key={r} value={r}>{r}</option>)}
              </select>
            </FormField>
          </div>

          {formData.role && (
            <div className="p-6 bg-blue-50 rounded-2xl border border-blue-100">
              <h3 className="font-bold text-blue-800 mb-2">Role-Based Information ({formData.role})</h3>
              <p className="text-sm text-blue-600">Provide specific details for: {formData.role}.</p>
            </div>
          )}

          <button className="w-full bg-gradient-to-r from-blue-600 to-purple-600 text-white py-4 rounded-xl font-bold hover:opacity-90 transition">
            Register Now
          </button>
        </form>
      </div>
    </div>
  );
};

export default Register;
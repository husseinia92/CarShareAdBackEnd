<p style="font-size: 22px; font-family: Arial, sans-serif;  color: #00044a;">
	<strong>Hello {{model.name}},</strong>
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	Your advertisement ({{model.adname}}) has been expired.
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	Thank you for using our services, looking forward to see you again.
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	You can check your advertisement statistics through <a href="{{model.portalurl}}" target="_blank" style="color: #007BFF; text-decoration: none;">Advytech</a></li> portal.
</p>
<h2>
	Advertisement statistics summary:
</h2>
<div class="container" style="margin-bottom: 20px;">
    <div class="row justify-content-center">
        <div class="col-12">
            <table border="1" width="100%" align="center" cellpadding="0" cellspacing="0">
                <tbody>
                    <tr>
                        <td>Advertisement name</td>
                        <td>{{model.adname}}</td>
                    </tr>
                    <tr>
                        <td>Start date</td>
                        <td>{{model.adstartdate}}</td>
                    </tr>
                    <tr>
                        <td>End date</td>
                        <td>{{model.adenddate}}</td>
                    </tr>
                    <tr>
                        <td>Total vehicles displayed</td>
                        <td>{{model.totalvehicles}}</td>
                    </tr>
                    <tr>
                        <td>Total advertisement display count</td>
                        <td>{{model.totaladcount}}</td>
                    </tr>
                    <tr>
                        <td>Total advertisement display time</td>
                        <td>{{model.totaladtime}}</td>
                    </tr>
                    <tr>
                        <td>Total leads count</td>
                        <td>{{model.totalleadscount}}</td>
                    </tr>
                    <tr>
                        <td>Total voucher scans</td>
                        <td>{{model.totalvoucherscans}}</td>
                    </tr>
                    <tr>
                        <td>Total voucher downloads</td>
                        <td>{{model.totalvoucherdownloads}}</td>
                    </tr>
                    <tr>
                        <td>Total advertisement redirects</td>
                        <td>{{model.totalurlscan}}</td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</div>

<table border="0" width="100%" align="center" cellpadding="0" cellspacing="0">
       <tr style="display:none;">
           <td align="center">
                <img src="{{model.advylogo}}" alt="Logo" width="175" height="175">
           </td>
       </tr>
        <tr>
            <td align="center">
                &copy; {{model.currentyear}} Advytech
            </td>
       </tr>
</table>

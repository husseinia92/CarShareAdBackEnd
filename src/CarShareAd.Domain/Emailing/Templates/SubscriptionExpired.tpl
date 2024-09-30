<h1
	style="font-size: 40px;  font-family: Arial, sans-serif;  color: #00044a;  font-weight: bold;  line-height: 1.2; margin-top: 50px;">
	{{model.title}}
</h1>
<p style="font-size: 24px; font-family: Arial, sans-serif;  color: #00044a;">
	<strong>Hi {{model.name}},</strong>
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	Your advertisement {{model.adname}} expired.
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	Thank you for using our services, looking forward to see you again.
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	You can check your advertisement statistics through our portal at {{model.portalurl}}
</p>
<h2>
	Advertisement statistics summary:
</h2>
 <div class="container">
                    <div class="row justify-content-center">
                        <div class="col-12">
                            <h4>Advertisment Name: {{model.adname}}</h4>
                            <h4>Start Date: {{model.adstartdate}}</h4>
                            <h4>End Date: {{model.adenddate}}</h4>
                            <h6>Total Vehicles Displayed The Advertisement: {{model.totalvehicles}}</h6>
                            <h6>Total Advertisement Display: {{model.totaladcount}}</h6>
                            <h6>Total Advertisement Display Time: {{model.totaladtime}}</h6>
                            <h6>Total Leads Count: {{model.totalleadscount}}</h6>
                            <h6>Total Voucher Scans: {{model.totalvoucherscans}}</h6>
                            <h6>Total Voucher Downloads: {{model.totalvoucherdownloads}}</h6>
                            <h6>Total External Resource Url Scan Count: {{model.totalurlscan}}</h6>
                        </div>
                    </div>
                </div>

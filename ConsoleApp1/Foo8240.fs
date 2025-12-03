namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8240 = Foo of Foo8239 | Bar

[<RequireQualifiedAccess>]
module Foo8240 =
    let foo: Foo8240 = Foo8240.Foo Foo8239.foo

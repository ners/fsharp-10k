namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8241 = Foo of Foo8240 | Bar

[<RequireQualifiedAccess>]
module Foo8241 =
    let foo: Foo8241 = Foo8241.Foo Foo8240.foo

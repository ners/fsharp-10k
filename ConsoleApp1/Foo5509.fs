namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5509 = Foo of Foo5508 | Bar

[<RequireQualifiedAccess>]
module Foo5509 =
    let foo: Foo5509 = Foo5509.Foo Foo5508.foo

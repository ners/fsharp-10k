namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5091 = Foo of Foo5090 | Bar

[<RequireQualifiedAccess>]
module Foo5091 =
    let foo: Foo5091 = Foo5091.Foo Foo5090.foo

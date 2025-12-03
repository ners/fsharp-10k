namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5111 = Foo of Foo5110 | Bar

[<RequireQualifiedAccess>]
module Foo5111 =
    let foo: Foo5111 = Foo5111.Foo Foo5110.foo

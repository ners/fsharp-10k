namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5850 = Foo of Foo5849 | Bar

[<RequireQualifiedAccess>]
module Foo5850 =
    let foo: Foo5850 = Foo5850.Foo Foo5849.foo

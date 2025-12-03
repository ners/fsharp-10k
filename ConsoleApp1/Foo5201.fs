namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5201 = Foo of Foo5200 | Bar

[<RequireQualifiedAccess>]
module Foo5201 =
    let foo: Foo5201 = Foo5201.Foo Foo5200.foo

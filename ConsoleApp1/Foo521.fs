namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo521 = Foo of Foo520 | Bar

[<RequireQualifiedAccess>]
module Foo521 =
    let foo: Foo521 = Foo521.Foo Foo520.foo

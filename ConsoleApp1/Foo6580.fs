namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6580 = Foo of Foo6579 | Bar

[<RequireQualifiedAccess>]
module Foo6580 =
    let foo: Foo6580 = Foo6580.Foo Foo6579.foo

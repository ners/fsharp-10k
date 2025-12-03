namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6490 = Foo of Foo6489 | Bar

[<RequireQualifiedAccess>]
module Foo6490 =
    let foo: Foo6490 = Foo6490.Foo Foo6489.foo

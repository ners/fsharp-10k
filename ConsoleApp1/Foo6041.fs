namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6041 = Foo of Foo6040 | Bar

[<RequireQualifiedAccess>]
module Foo6041 =
    let foo: Foo6041 = Foo6041.Foo Foo6040.foo

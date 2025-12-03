namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6549 = Foo of Foo6548 | Bar

[<RequireQualifiedAccess>]
module Foo6549 =
    let foo: Foo6549 = Foo6549.Foo Foo6548.foo

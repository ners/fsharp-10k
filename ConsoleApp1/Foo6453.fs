namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6453 = Foo of Foo6452 | Bar

[<RequireQualifiedAccess>]
module Foo6453 =
    let foo: Foo6453 = Foo6453.Foo Foo6452.foo

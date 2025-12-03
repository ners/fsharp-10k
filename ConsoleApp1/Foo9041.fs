namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9041 = Foo of Foo9040 | Bar

[<RequireQualifiedAccess>]
module Foo9041 =
    let foo: Foo9041 = Foo9041.Foo Foo9040.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9438 = Foo of Foo9437 | Bar

[<RequireQualifiedAccess>]
module Foo9438 =
    let foo: Foo9438 = Foo9438.Foo Foo9437.foo

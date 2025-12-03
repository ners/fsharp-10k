namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9563 = Foo of Foo9562 | Bar

[<RequireQualifiedAccess>]
module Foo9563 =
    let foo: Foo9563 = Foo9563.Foo Foo9562.foo

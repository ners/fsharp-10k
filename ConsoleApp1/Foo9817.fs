namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9817 = Foo of Foo9816 | Bar

[<RequireQualifiedAccess>]
module Foo9817 =
    let foo: Foo9817 = Foo9817.Foo Foo9816.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9712 = Foo of Foo9711 | Bar

[<RequireQualifiedAccess>]
module Foo9712 =
    let foo: Foo9712 = Foo9712.Foo Foo9711.foo

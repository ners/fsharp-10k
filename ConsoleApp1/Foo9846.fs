namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9846 = Foo of Foo9845 | Bar

[<RequireQualifiedAccess>]
module Foo9846 =
    let foo: Foo9846 = Foo9846.Foo Foo9845.foo

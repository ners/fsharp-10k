namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9090 = Foo of Foo9089 | Bar

[<RequireQualifiedAccess>]
module Foo9090 =
    let foo: Foo9090 = Foo9090.Foo Foo9089.foo

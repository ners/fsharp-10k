namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9865 = Foo of Foo9864 | Bar

[<RequireQualifiedAccess>]
module Foo9865 =
    let foo: Foo9865 = Foo9865.Foo Foo9864.foo

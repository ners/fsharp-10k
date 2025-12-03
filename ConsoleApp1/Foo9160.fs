namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9160 = Foo of Foo9159 | Bar

[<RequireQualifiedAccess>]
module Foo9160 =
    let foo: Foo9160 = Foo9160.Foo Foo9159.foo

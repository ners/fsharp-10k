namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9881 = Foo of Foo9880 | Bar

[<RequireQualifiedAccess>]
module Foo9881 =
    let foo: Foo9881 = Foo9881.Foo Foo9880.foo

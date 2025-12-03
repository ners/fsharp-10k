namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9091 = Foo of Foo9090 | Bar

[<RequireQualifiedAccess>]
module Foo9091 =
    let foo: Foo9091 = Foo9091.Foo Foo9090.foo

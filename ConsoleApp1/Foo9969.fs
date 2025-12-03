namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9969 = Foo of Foo9968 | Bar

[<RequireQualifiedAccess>]
module Foo9969 =
    let foo: Foo9969 = Foo9969.Foo Foo9968.foo

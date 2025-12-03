namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9266 = Foo of Foo9265 | Bar

[<RequireQualifiedAccess>]
module Foo9266 =
    let foo: Foo9266 = Foo9266.Foo Foo9265.foo

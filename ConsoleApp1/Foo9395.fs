namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9395 = Foo of Foo9394 | Bar

[<RequireQualifiedAccess>]
module Foo9395 =
    let foo: Foo9395 = Foo9395.Foo Foo9394.foo

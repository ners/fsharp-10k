namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2395 = Foo of Foo2394 | Bar

[<RequireQualifiedAccess>]
module Foo2395 =
    let foo: Foo2395 = Foo2395.Foo Foo2394.foo

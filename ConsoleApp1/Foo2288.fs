namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2288 = Foo of Foo2287 | Bar

[<RequireQualifiedAccess>]
module Foo2288 =
    let foo: Foo2288 = Foo2288.Foo Foo2287.foo

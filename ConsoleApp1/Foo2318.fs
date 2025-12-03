namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2318 = Foo of Foo2317 | Bar

[<RequireQualifiedAccess>]
module Foo2318 =
    let foo: Foo2318 = Foo2318.Foo Foo2317.foo

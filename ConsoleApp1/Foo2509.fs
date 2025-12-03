namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2509 = Foo of Foo2508 | Bar

[<RequireQualifiedAccess>]
module Foo2509 =
    let foo: Foo2509 = Foo2509.Foo Foo2508.foo

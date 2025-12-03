namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2397 = Foo of Foo2396 | Bar

[<RequireQualifiedAccess>]
module Foo2397 =
    let foo: Foo2397 = Foo2397.Foo Foo2396.foo

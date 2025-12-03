namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2307 = Foo of Foo2306 | Bar

[<RequireQualifiedAccess>]
module Foo2307 =
    let foo: Foo2307 = Foo2307.Foo Foo2306.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2259 = Foo of Foo2258 | Bar

[<RequireQualifiedAccess>]
module Foo2259 =
    let foo: Foo2259 = Foo2259.Foo Foo2258.foo

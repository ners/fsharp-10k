namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2306 = Foo of Foo2305 | Bar

[<RequireQualifiedAccess>]
module Foo2306 =
    let foo: Foo2306 = Foo2306.Foo Foo2305.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2370 = Foo of Foo2369 | Bar

[<RequireQualifiedAccess>]
module Foo2370 =
    let foo: Foo2370 = Foo2370.Foo Foo2369.foo

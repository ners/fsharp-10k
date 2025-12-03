namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2490 = Foo of Foo2489 | Bar

[<RequireQualifiedAccess>]
module Foo2490 =
    let foo: Foo2490 = Foo2490.Foo Foo2489.foo

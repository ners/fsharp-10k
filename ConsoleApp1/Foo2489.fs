namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2489 = Foo of Foo2488 | Bar

[<RequireQualifiedAccess>]
module Foo2489 =
    let foo: Foo2489 = Foo2489.Foo Foo2488.foo

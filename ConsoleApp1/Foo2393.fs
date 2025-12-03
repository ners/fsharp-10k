namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2393 = Foo of Foo2392 | Bar

[<RequireQualifiedAccess>]
module Foo2393 =
    let foo: Foo2393 = Foo2393.Foo Foo2392.foo

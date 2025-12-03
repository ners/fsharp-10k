namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2410 = Foo of Foo2409 | Bar

[<RequireQualifiedAccess>]
module Foo2410 =
    let foo: Foo2410 = Foo2410.Foo Foo2409.foo

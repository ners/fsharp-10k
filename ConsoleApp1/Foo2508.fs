namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2508 = Foo of Foo2507 | Bar

[<RequireQualifiedAccess>]
module Foo2508 =
    let foo: Foo2508 = Foo2508.Foo Foo2507.foo

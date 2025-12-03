namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2507 = Foo of Foo2506 | Bar

[<RequireQualifiedAccess>]
module Foo2507 =
    let foo: Foo2507 = Foo2507.Foo Foo2506.foo

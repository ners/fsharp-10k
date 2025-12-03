namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2419 = Foo of Foo2418 | Bar

[<RequireQualifiedAccess>]
module Foo2419 =
    let foo: Foo2419 = Foo2419.Foo Foo2418.foo

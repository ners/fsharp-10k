namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2366 = Foo of Foo2365 | Bar

[<RequireQualifiedAccess>]
module Foo2366 =
    let foo: Foo2366 = Foo2366.Foo Foo2365.foo

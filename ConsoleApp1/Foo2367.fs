namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2367 = Foo of Foo2366 | Bar

[<RequireQualifiedAccess>]
module Foo2367 =
    let foo: Foo2367 = Foo2367.Foo Foo2366.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2071 = Foo of Foo2070 | Bar

[<RequireQualifiedAccess>]
module Foo2071 =
    let foo: Foo2071 = Foo2071.Foo Foo2070.foo

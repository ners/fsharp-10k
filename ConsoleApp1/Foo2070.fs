namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2070 = Foo of Foo2069 | Bar

[<RequireQualifiedAccess>]
module Foo2070 =
    let foo: Foo2070 = Foo2070.Foo Foo2069.foo

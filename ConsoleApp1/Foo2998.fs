namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2998 = Foo of Foo2997 | Bar

[<RequireQualifiedAccess>]
module Foo2998 =
    let foo: Foo2998 = Foo2998.Foo Foo2997.foo

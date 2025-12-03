namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2999 = Foo of Foo2998 | Bar

[<RequireQualifiedAccess>]
module Foo2999 =
    let foo: Foo2999 = Foo2999.Foo Foo2998.foo

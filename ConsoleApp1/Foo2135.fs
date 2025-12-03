namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2135 = Foo of Foo2134 | Bar

[<RequireQualifiedAccess>]
module Foo2135 =
    let foo: Foo2135 = Foo2135.Foo Foo2134.foo

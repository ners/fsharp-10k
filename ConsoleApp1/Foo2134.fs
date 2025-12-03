namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2134 = Foo of Foo2133 | Bar

[<RequireQualifiedAccess>]
module Foo2134 =
    let foo: Foo2134 = Foo2134.Foo Foo2133.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2062 = Foo of Foo2061 | Bar

[<RequireQualifiedAccess>]
module Foo2062 =
    let foo: Foo2062 = Foo2062.Foo Foo2061.foo

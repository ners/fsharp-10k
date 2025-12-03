namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2063 = Foo of Foo2062 | Bar

[<RequireQualifiedAccess>]
module Foo2063 =
    let foo: Foo2063 = Foo2063.Foo Foo2062.foo

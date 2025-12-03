namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2212 = Foo of Foo2211 | Bar

[<RequireQualifiedAccess>]
module Foo2212 =
    let foo: Foo2212 = Foo2212.Foo Foo2211.foo

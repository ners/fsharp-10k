namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2177 = Foo of Foo2176 | Bar

[<RequireQualifiedAccess>]
module Foo2177 =
    let foo: Foo2177 = Foo2177.Foo Foo2176.foo

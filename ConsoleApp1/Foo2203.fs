namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2203 = Foo of Foo2202 | Bar

[<RequireQualifiedAccess>]
module Foo2203 =
    let foo: Foo2203 = Foo2203.Foo Foo2202.foo

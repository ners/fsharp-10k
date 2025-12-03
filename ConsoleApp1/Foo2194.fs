namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2194 = Foo of Foo2193 | Bar

[<RequireQualifiedAccess>]
module Foo2194 =
    let foo: Foo2194 = Foo2194.Foo Foo2193.foo

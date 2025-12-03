namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2193 = Foo of Foo2192 | Bar

[<RequireQualifiedAccess>]
module Foo2193 =
    let foo: Foo2193 = Foo2193.Foo Foo2192.foo

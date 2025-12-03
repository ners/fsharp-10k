namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2241 = Foo of Foo2240 | Bar

[<RequireQualifiedAccess>]
module Foo2241 =
    let foo: Foo2241 = Foo2241.Foo Foo2240.foo

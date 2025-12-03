namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2242 = Foo of Foo2241 | Bar

[<RequireQualifiedAccess>]
module Foo2242 =
    let foo: Foo2242 = Foo2242.Foo Foo2241.foo

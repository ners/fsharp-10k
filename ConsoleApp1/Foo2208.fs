namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2208 = Foo of Foo2207 | Bar

[<RequireQualifiedAccess>]
module Foo2208 =
    let foo: Foo2208 = Foo2208.Foo Foo2207.foo

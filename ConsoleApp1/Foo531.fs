namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo531 = Foo of Foo530 | Bar

[<RequireQualifiedAccess>]
module Foo531 =
    let foo: Foo531 = Foo531.Foo Foo530.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5762 = Foo of Foo5761 | Bar

[<RequireQualifiedAccess>]
module Foo5762 =
    let foo: Foo5762 = Foo5762.Foo Foo5761.foo

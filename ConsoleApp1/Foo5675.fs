namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5675 = Foo of Foo5674 | Bar

[<RequireQualifiedAccess>]
module Foo5675 =
    let foo: Foo5675 = Foo5675.Foo Foo5674.foo

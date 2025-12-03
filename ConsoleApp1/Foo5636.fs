namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5636 = Foo of Foo5635 | Bar

[<RequireQualifiedAccess>]
module Foo5636 =
    let foo: Foo5636 = Foo5636.Foo Foo5635.foo

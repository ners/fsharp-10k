namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4636 = Foo of Foo4635 | Bar

[<RequireQualifiedAccess>]
module Foo4636 =
    let foo: Foo4636 = Foo4636.Foo Foo4635.foo

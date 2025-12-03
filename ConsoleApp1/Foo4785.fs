namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4785 = Foo of Foo4784 | Bar

[<RequireQualifiedAccess>]
module Foo4785 =
    let foo: Foo4785 = Foo4785.Foo Foo4784.foo

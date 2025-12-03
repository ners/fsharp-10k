namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5785 = Foo of Foo5784 | Bar

[<RequireQualifiedAccess>]
module Foo5785 =
    let foo: Foo5785 = Foo5785.Foo Foo5784.foo

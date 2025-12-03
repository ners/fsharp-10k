namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo744 = Foo of Foo743 | Bar

[<RequireQualifiedAccess>]
module Foo744 =
    let foo: Foo744 = Foo744.Foo Foo743.foo

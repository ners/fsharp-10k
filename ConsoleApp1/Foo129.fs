namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo129 = Foo of Foo128 | Bar

[<RequireQualifiedAccess>]
module Foo129 =
    let foo: Foo129 = Foo129.Foo Foo128.foo

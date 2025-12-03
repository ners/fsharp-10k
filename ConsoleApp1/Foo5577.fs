namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5577 = Foo of Foo5576 | Bar

[<RequireQualifiedAccess>]
module Foo5577 =
    let foo: Foo5577 = Foo5577.Foo Foo5576.foo

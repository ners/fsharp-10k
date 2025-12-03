namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5511 = Foo of Foo5510 | Bar

[<RequireQualifiedAccess>]
module Foo5511 =
    let foo: Foo5511 = Foo5511.Foo Foo5510.foo

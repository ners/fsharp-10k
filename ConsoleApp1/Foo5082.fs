namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5082 = Foo of Foo5081 | Bar

[<RequireQualifiedAccess>]
module Foo5082 =
    let foo: Foo5082 = Foo5082.Foo Foo5081.foo

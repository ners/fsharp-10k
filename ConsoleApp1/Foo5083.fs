namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5083 = Foo of Foo5082 | Bar

[<RequireQualifiedAccess>]
module Foo5083 =
    let foo: Foo5083 = Foo5083.Foo Foo5082.foo

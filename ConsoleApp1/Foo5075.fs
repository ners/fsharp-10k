namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5075 = Foo of Foo5074 | Bar

[<RequireQualifiedAccess>]
module Foo5075 =
    let foo: Foo5075 = Foo5075.Foo Foo5074.foo

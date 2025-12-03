namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5647 = Foo of Foo5646 | Bar

[<RequireQualifiedAccess>]
module Foo5647 =
    let foo: Foo5647 = Foo5647.Foo Foo5646.foo

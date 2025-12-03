namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5240 = Foo of Foo5239 | Bar

[<RequireQualifiedAccess>]
module Foo5240 =
    let foo: Foo5240 = Foo5240.Foo Foo5239.foo

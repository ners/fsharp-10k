namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1006 = Foo of Foo1005 | Bar

[<RequireQualifiedAccess>]
module Foo1006 =
    let foo: Foo1006 = Foo1006.Foo Foo1005.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1007 = Foo of Foo1006 | Bar

[<RequireQualifiedAccess>]
module Foo1007 =
    let foo: Foo1007 = Foo1007.Foo Foo1006.foo

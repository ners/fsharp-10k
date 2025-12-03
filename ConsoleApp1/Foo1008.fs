namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1008 = Foo of Foo1007 | Bar

[<RequireQualifiedAccess>]
module Foo1008 =
    let foo: Foo1008 = Foo1008.Foo Foo1007.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1005 = Foo of Foo1004 | Bar

[<RequireQualifiedAccess>]
module Foo1005 =
    let foo: Foo1005 = Foo1005.Foo Foo1004.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1167 = Foo of Foo1166 | Bar

[<RequireQualifiedAccess>]
module Foo1167 =
    let foo: Foo1167 = Foo1167.Foo Foo1166.foo

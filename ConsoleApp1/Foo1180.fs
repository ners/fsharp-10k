namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1180 = Foo of Foo1179 | Bar

[<RequireQualifiedAccess>]
module Foo1180 =
    let foo: Foo1180 = Foo1180.Foo Foo1179.foo

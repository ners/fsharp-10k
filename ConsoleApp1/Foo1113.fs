namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1113 = Foo of Foo1112 | Bar

[<RequireQualifiedAccess>]
module Foo1113 =
    let foo: Foo1113 = Foo1113.Foo Foo1112.foo

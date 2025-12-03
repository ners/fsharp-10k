namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1065 = Foo of Foo1064 | Bar

[<RequireQualifiedAccess>]
module Foo1065 =
    let foo: Foo1065 = Foo1065.Foo Foo1064.foo

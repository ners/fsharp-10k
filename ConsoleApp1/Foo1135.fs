namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1135 = Foo of Foo1134 | Bar

[<RequireQualifiedAccess>]
module Foo1135 =
    let foo: Foo1135 = Foo1135.Foo Foo1134.foo

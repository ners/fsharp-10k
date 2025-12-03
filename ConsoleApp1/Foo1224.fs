namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1224 = Foo of Foo1223 | Bar

[<RequireQualifiedAccess>]
module Foo1224 =
    let foo: Foo1224 = Foo1224.Foo Foo1223.foo

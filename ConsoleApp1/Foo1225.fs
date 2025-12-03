namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1225 = Foo of Foo1224 | Bar

[<RequireQualifiedAccess>]
module Foo1225 =
    let foo: Foo1225 = Foo1225.Foo Foo1224.foo

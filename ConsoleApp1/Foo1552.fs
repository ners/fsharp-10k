namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1552 = Foo of Foo1551 | Bar

[<RequireQualifiedAccess>]
module Foo1552 =
    let foo: Foo1552 = Foo1552.Foo Foo1551.foo

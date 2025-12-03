namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1506 = Foo of Foo1505 | Bar

[<RequireQualifiedAccess>]
module Foo1506 =
    let foo: Foo1506 = Foo1506.Foo Foo1505.foo

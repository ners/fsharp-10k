namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1439 = Foo of Foo1438 | Bar

[<RequireQualifiedAccess>]
module Foo1439 =
    let foo: Foo1439 = Foo1439.Foo Foo1438.foo

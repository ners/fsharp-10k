namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1701 = Foo of Foo1700 | Bar

[<RequireQualifiedAccess>]
module Foo1701 =
    let foo: Foo1701 = Foo1701.Foo Foo1700.foo

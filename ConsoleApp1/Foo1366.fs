namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1366 = Foo of Foo1365 | Bar

[<RequireQualifiedAccess>]
module Foo1366 =
    let foo: Foo1366 = Foo1366.Foo Foo1365.foo

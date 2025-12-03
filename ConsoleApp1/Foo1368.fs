namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1368 = Foo of Foo1367 | Bar

[<RequireQualifiedAccess>]
module Foo1368 =
    let foo: Foo1368 = Foo1368.Foo Foo1367.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1243 = Foo of Foo1242 | Bar

[<RequireQualifiedAccess>]
module Foo1243 =
    let foo: Foo1243 = Foo1243.Foo Foo1242.foo

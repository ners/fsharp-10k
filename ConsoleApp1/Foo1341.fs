namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1341 = Foo of Foo1340 | Bar

[<RequireQualifiedAccess>]
module Foo1341 =
    let foo: Foo1341 = Foo1341.Foo Foo1340.foo

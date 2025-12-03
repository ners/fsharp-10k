namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1353 = Foo of Foo1352 | Bar

[<RequireQualifiedAccess>]
module Foo1353 =
    let foo: Foo1353 = Foo1353.Foo Foo1352.foo

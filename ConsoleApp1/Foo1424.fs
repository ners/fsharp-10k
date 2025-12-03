namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1424 = Foo of Foo1423 | Bar

[<RequireQualifiedAccess>]
module Foo1424 =
    let foo: Foo1424 = Foo1424.Foo Foo1423.foo

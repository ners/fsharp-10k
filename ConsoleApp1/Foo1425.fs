namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1425 = Foo of Foo1424 | Bar

[<RequireQualifiedAccess>]
module Foo1425 =
    let foo: Foo1425 = Foo1425.Foo Foo1424.foo

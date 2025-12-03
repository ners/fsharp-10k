namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1391 = Foo of Foo1390 | Bar

[<RequireQualifiedAccess>]
module Foo1391 =
    let foo: Foo1391 = Foo1391.Foo Foo1390.foo

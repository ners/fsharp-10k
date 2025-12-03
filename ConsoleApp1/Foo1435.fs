namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1435 = Foo of Foo1434 | Bar

[<RequireQualifiedAccess>]
module Foo1435 =
    let foo: Foo1435 = Foo1435.Foo Foo1434.foo

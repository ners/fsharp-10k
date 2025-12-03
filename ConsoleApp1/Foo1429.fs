namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1429 = Foo of Foo1428 | Bar

[<RequireQualifiedAccess>]
module Foo1429 =
    let foo: Foo1429 = Foo1429.Foo Foo1428.foo

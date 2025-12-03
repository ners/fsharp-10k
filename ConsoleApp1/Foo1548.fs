namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1548 = Foo of Foo1547 | Bar

[<RequireQualifiedAccess>]
module Foo1548 =
    let foo: Foo1548 = Foo1548.Foo Foo1547.foo

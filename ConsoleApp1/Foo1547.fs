namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1547 = Foo of Foo1546 | Bar

[<RequireQualifiedAccess>]
module Foo1547 =
    let foo: Foo1547 = Foo1547.Foo Foo1546.foo

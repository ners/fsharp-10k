namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1574 = Foo of Foo1573 | Bar

[<RequireQualifiedAccess>]
module Foo1574 =
    let foo: Foo1574 = Foo1574.Foo Foo1573.foo

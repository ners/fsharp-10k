namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1575 = Foo of Foo1574 | Bar

[<RequireQualifiedAccess>]
module Foo1575 =
    let foo: Foo1575 = Foo1575.Foo Foo1574.foo

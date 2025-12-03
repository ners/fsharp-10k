namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2626 = Foo of Foo2625 | Bar

[<RequireQualifiedAccess>]
module Foo2626 =
    let foo: Foo2626 = Foo2626.Foo Foo2625.foo

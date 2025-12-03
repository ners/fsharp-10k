namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3000 = Foo of Foo2999 | Bar

[<RequireQualifiedAccess>]
module Foo3000 =
    let foo: Foo3000 = Foo3000.Foo Foo2999.foo

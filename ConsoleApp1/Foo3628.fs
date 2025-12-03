namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3628 = Foo of Foo3627 | Bar

[<RequireQualifiedAccess>]
module Foo3628 =
    let foo: Foo3628 = Foo3628.Foo Foo3627.foo

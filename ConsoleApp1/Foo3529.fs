namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3529 = Foo of Foo3528 | Bar

[<RequireQualifiedAccess>]
module Foo3529 =
    let foo: Foo3529 = Foo3529.Foo Foo3528.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3667 = Foo of Foo3666 | Bar

[<RequireQualifiedAccess>]
module Foo3667 =
    let foo: Foo3667 = Foo3667.Foo Foo3666.foo

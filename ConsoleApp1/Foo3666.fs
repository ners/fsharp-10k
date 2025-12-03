namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3666 = Foo of Foo3665 | Bar

[<RequireQualifiedAccess>]
module Foo3666 =
    let foo: Foo3666 = Foo3666.Foo Foo3665.foo

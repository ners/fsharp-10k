namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3988 = Foo of Foo3987 | Bar

[<RequireQualifiedAccess>]
module Foo3988 =
    let foo: Foo3988 = Foo3988.Foo Foo3987.foo

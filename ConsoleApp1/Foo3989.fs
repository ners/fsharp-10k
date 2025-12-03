namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3989 = Foo of Foo3988 | Bar

[<RequireQualifiedAccess>]
module Foo3989 =
    let foo: Foo3989 = Foo3989.Foo Foo3988.foo

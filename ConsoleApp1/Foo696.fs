namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo696 = Foo of Foo695 | Bar

[<RequireQualifiedAccess>]
module Foo696 =
    let foo: Foo696 = Foo696.Foo Foo695.foo

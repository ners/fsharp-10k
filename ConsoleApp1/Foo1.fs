namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1 = Foo of int | Bar

[<RequireQualifiedAccess>]
module Foo1 =
    let foo: Foo1 = Foo1.Bar

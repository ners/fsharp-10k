namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3233 = Foo of Foo3232 | Bar

[<RequireQualifiedAccess>]
module Foo3233 =
    let foo: Foo3233 = Foo3233.Foo Foo3232.foo

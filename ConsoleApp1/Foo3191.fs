namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3191 = Foo of Foo3190 | Bar

[<RequireQualifiedAccess>]
module Foo3191 =
    let foo: Foo3191 = Foo3191.Foo Foo3190.foo

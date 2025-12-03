namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3190 = Foo of Foo3189 | Bar

[<RequireQualifiedAccess>]
module Foo3190 =
    let foo: Foo3190 = Foo3190.Foo Foo3189.foo

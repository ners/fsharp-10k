namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3485 = Foo of Foo3484 | Bar

[<RequireQualifiedAccess>]
module Foo3485 =
    let foo: Foo3485 = Foo3485.Foo Foo3484.foo

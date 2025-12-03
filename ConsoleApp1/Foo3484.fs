namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3484 = Foo of Foo3483 | Bar

[<RequireQualifiedAccess>]
module Foo3484 =
    let foo: Foo3484 = Foo3484.Foo Foo3483.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3349 = Foo of Foo3348 | Bar

[<RequireQualifiedAccess>]
module Foo3349 =
    let foo: Foo3349 = Foo3349.Foo Foo3348.foo

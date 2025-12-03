namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3574 = Foo of Foo3573 | Bar

[<RequireQualifiedAccess>]
module Foo3574 =
    let foo: Foo3574 = Foo3574.Foo Foo3573.foo

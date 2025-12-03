namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3594 = Foo of Foo3593 | Bar

[<RequireQualifiedAccess>]
module Foo3594 =
    let foo: Foo3594 = Foo3594.Foo Foo3593.foo

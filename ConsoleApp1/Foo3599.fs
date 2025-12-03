namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3599 = Foo of Foo3598 | Bar

[<RequireQualifiedAccess>]
module Foo3599 =
    let foo: Foo3599 = Foo3599.Foo Foo3598.foo

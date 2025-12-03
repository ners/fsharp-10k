namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3434 = Foo of Foo3433 | Bar

[<RequireQualifiedAccess>]
module Foo3434 =
    let foo: Foo3434 = Foo3434.Foo Foo3433.foo

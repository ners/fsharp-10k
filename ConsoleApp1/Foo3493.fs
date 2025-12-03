namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3493 = Foo of Foo3492 | Bar

[<RequireQualifiedAccess>]
module Foo3493 =
    let foo: Foo3493 = Foo3493.Foo Foo3492.foo

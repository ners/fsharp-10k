namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3558 = Foo of Foo3557 | Bar

[<RequireQualifiedAccess>]
module Foo3558 =
    let foo: Foo3558 = Foo3558.Foo Foo3557.foo

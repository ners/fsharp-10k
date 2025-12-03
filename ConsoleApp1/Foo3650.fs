namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3650 = Foo of Foo3649 | Bar

[<RequireQualifiedAccess>]
module Foo3650 =
    let foo: Foo3650 = Foo3650.Foo Foo3649.foo

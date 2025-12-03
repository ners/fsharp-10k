namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3651 = Foo of Foo3650 | Bar

[<RequireQualifiedAccess>]
module Foo3651 =
    let foo: Foo3651 = Foo3651.Foo Foo3650.foo

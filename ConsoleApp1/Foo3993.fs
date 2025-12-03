namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3993 = Foo of Foo3992 | Bar

[<RequireQualifiedAccess>]
module Foo3993 =
    let foo: Foo3993 = Foo3993.Foo Foo3992.foo

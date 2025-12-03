namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3061 = Foo of Foo3060 | Bar

[<RequireQualifiedAccess>]
module Foo3061 =
    let foo: Foo3061 = Foo3061.Foo Foo3060.foo

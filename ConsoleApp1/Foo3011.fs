namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3011 = Foo of Foo3010 | Bar

[<RequireQualifiedAccess>]
module Foo3011 =
    let foo: Foo3011 = Foo3011.Foo Foo3010.foo

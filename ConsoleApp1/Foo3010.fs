namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3010 = Foo of Foo3009 | Bar

[<RequireQualifiedAccess>]
module Foo3010 =
    let foo: Foo3010 = Foo3010.Foo Foo3009.foo

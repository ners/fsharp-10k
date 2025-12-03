namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3208 = Foo of Foo3207 | Bar

[<RequireQualifiedAccess>]
module Foo3208 =
    let foo: Foo3208 = Foo3208.Foo Foo3207.foo

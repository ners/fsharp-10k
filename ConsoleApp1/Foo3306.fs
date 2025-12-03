namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3306 = Foo of Foo3305 | Bar

[<RequireQualifiedAccess>]
module Foo3306 =
    let foo: Foo3306 = Foo3306.Foo Foo3305.foo

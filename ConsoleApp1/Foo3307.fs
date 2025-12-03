namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3307 = Foo of Foo3306 | Bar

[<RequireQualifiedAccess>]
module Foo3307 =
    let foo: Foo3307 = Foo3307.Foo Foo3306.foo

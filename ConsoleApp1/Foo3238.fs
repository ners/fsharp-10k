namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3238 = Foo of Foo3237 | Bar

[<RequireQualifiedAccess>]
module Foo3238 =
    let foo: Foo3238 = Foo3238.Foo Foo3237.foo

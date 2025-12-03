namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3237 = Foo of Foo3236 | Bar

[<RequireQualifiedAccess>]
module Foo3237 =
    let foo: Foo3237 = Foo3237.Foo Foo3236.foo

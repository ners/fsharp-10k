namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3559 = Foo of Foo3558 | Bar

[<RequireQualifiedAccess>]
module Foo3559 =
    let foo: Foo3559 = Foo3559.Foo Foo3558.foo

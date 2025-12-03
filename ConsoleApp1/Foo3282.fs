namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3282 = Foo of Foo3281 | Bar

[<RequireQualifiedAccess>]
module Foo3282 =
    let foo: Foo3282 = Foo3282.Foo Foo3281.foo

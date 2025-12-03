namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3414 = Foo of Foo3413 | Bar

[<RequireQualifiedAccess>]
module Foo3414 =
    let foo: Foo3414 = Foo3414.Foo Foo3413.foo

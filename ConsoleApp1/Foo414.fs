namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo414 = Foo of Foo413 | Bar

[<RequireQualifiedAccess>]
module Foo414 =
    let foo: Foo414 = Foo414.Foo Foo413.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3413 = Foo of Foo3412 | Bar

[<RequireQualifiedAccess>]
module Foo3413 =
    let foo: Foo3413 = Foo3413.Foo Foo3412.foo

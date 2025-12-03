namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4414 = Foo of Foo4413 | Bar

[<RequireQualifiedAccess>]
module Foo4414 =
    let foo: Foo4414 = Foo4414.Foo Foo4413.foo

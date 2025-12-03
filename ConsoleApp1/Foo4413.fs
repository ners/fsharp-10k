namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4413 = Foo of Foo4412 | Bar

[<RequireQualifiedAccess>]
module Foo4413 =
    let foo: Foo4413 = Foo4413.Foo Foo4412.foo

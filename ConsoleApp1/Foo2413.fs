namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2413 = Foo of Foo2412 | Bar

[<RequireQualifiedAccess>]
module Foo2413 =
    let foo: Foo2413 = Foo2413.Foo Foo2412.foo

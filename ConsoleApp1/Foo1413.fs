namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1413 = Foo of Foo1412 | Bar

[<RequireQualifiedAccess>]
module Foo1413 =
    let foo: Foo1413 = Foo1413.Foo Foo1412.foo

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9414 = Foo of Foo9413 | Bar

[<RequireQualifiedAccess>]
module Foo9414 =
    let foo: Foo9414 = Foo9414.Foo Foo9413.foo

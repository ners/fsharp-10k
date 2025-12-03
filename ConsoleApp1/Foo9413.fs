namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9413 = Foo of Foo9412 | Bar

[<RequireQualifiedAccess>]
module Foo9413 =
    let foo: Foo9413 = Foo9413.Foo Foo9412.foo

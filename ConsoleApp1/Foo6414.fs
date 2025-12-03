namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6414 = Foo of Foo6413 | Bar

[<RequireQualifiedAccess>]
module Foo6414 =
    let foo: Foo6414 = Foo6414.Foo Foo6413.foo

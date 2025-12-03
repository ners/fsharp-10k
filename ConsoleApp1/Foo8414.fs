namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8414 = Foo of Foo8413 | Bar

[<RequireQualifiedAccess>]
module Foo8414 =
    let foo: Foo8414 = Foo8414.Foo Foo8413.foo

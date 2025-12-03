namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8413 = Foo of Foo8412 | Bar

[<RequireQualifiedAccess>]
module Foo8413 =
    let foo: Foo8413 = Foo8413.Foo Foo8412.foo

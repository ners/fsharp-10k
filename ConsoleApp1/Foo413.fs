namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo413 = Foo of Foo412 | Bar

[<RequireQualifiedAccess>]
module Foo413 =
    let foo: Foo413 = Foo413.Foo Foo412.foo

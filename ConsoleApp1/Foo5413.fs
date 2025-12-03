namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5413 = Foo of Foo5412 | Bar

[<RequireQualifiedAccess>]
module Foo5413 =
    let foo: Foo5413 = Foo5413.Foo Foo5412.foo

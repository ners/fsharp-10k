namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5414 = Foo of Foo5413 | Bar

[<RequireQualifiedAccess>]
module Foo5414 =
    let foo: Foo5414 = Foo5414.Foo Foo5413.foo

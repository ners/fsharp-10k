namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo134 = Foo of Foo133 | Bar

[<RequireQualifiedAccess>]
module Foo134 =
    let foo: Foo134 = Foo134.Foo Foo133.foo

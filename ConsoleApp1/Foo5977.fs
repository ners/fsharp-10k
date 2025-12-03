namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5977 = Foo of Foo5976 | Bar

[<RequireQualifiedAccess>]
module Foo5977 =
    let foo: Foo5977 = Foo5977.Foo Foo5976.foo

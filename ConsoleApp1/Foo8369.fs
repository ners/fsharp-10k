namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8369 = Foo of Foo8368 | Bar

[<RequireQualifiedAccess>]
module Foo8369 =
    let foo: Foo8369 = Foo8369.Foo Foo8368.foo

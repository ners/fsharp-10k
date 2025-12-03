namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4365 = Foo of Foo4364 | Bar

[<RequireQualifiedAccess>]
module Foo4365 =
    let foo: Foo4365 = Foo4365.Foo Foo4364.foo

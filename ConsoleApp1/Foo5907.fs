namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5907 = Foo of Foo5906 | Bar

[<RequireQualifiedAccess>]
module Foo5907 =
    let foo: Foo5907 = Foo5907.Foo Foo5906.foo

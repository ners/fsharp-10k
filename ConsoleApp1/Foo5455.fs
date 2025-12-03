namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5455 = Foo of Foo5454 | Bar

[<RequireQualifiedAccess>]
module Foo5455 =
    let foo: Foo5455 = Foo5455.Foo Foo5454.foo

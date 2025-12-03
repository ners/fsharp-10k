namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo543 = Foo of Foo542 | Bar

[<RequireQualifiedAccess>]
module Foo543 =
    let foo: Foo543 = Foo543.Foo Foo542.foo

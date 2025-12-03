namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo986 = Foo of Foo985 | Bar

[<RequireQualifiedAccess>]
module Foo986 =
    let foo: Foo986 = Foo986.Foo Foo985.foo

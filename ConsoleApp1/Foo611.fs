namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo611 = Foo of Foo610 | Bar

[<RequireQualifiedAccess>]
module Foo611 =
    let foo: Foo611 = Foo611.Foo Foo610.foo

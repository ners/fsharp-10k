namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8988 = Foo of Foo8987 | Bar

[<RequireQualifiedAccess>]
module Foo8988 =
    let foo: Foo8988 = Foo8988.Foo Foo8987.foo

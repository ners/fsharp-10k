namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo989 = Foo of Foo988 | Bar

[<RequireQualifiedAccess>]
module Foo989 =
    let foo: Foo989 = Foo989.Foo Foo988.foo

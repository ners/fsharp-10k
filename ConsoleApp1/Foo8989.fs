namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8989 = Foo of Foo8988 | Bar

[<RequireQualifiedAccess>]
module Foo8989 =
    let foo: Foo8989 = Foo8989.Foo Foo8988.foo

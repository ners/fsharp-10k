namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo990 = Foo of Foo989 | Bar

[<RequireQualifiedAccess>]
module Foo990 =
    let foo: Foo990 = Foo990.Foo Foo989.foo

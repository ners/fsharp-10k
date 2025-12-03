namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo970 = Foo of Foo969 | Bar

[<RequireQualifiedAccess>]
module Foo970 =
    let foo: Foo970 = Foo970.Foo Foo969.foo

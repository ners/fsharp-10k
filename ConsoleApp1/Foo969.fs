namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo969 = Foo of Foo968 | Bar

[<RequireQualifiedAccess>]
module Foo969 =
    let foo: Foo969 = Foo969.Foo Foo968.foo

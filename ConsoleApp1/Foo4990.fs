namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4990 =
    | Foo of Foo4989
    | Bar

[<RequireQualifiedAccess>]
module Foo4990 =
    let foo: Foo4990 = Foo4990.Foo Foo4989.foo

    let tryGetFoo (foo: Foo4990) : Foo4989 option =
        match foo with
        | Foo4990.Foo foo -> Some foo
        | Foo4990.Bar -> None

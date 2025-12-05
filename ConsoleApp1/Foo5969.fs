namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5969 =
    | Foo of Foo5968
    | Bar

[<RequireQualifiedAccess>]
module Foo5969 =
    let foo: Foo5969 = Foo5969.Foo Foo5968.foo

    let tryGetFoo (foo: Foo5969) : Foo5968 option =
        match foo with
        | Foo5969.Foo foo -> Some foo
        | Foo5969.Bar -> None

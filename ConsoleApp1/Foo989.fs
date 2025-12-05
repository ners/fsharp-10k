namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo989 =
    | Foo of Foo988
    | Bar

[<RequireQualifiedAccess>]
module Foo989 =
    let foo: Foo989 = Foo989.Foo Foo988.foo

    let tryGetFoo (foo: Foo989) : Foo988 option =
        match foo with
        | Foo989.Foo foo -> Some foo
        | Foo989.Bar -> None

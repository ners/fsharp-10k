namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo990 =
    | Foo of Foo989
    | Bar

[<RequireQualifiedAccess>]
module Foo990 =
    let foo: Foo990 = Foo990.Foo Foo989.foo

    let tryGetFoo (foo: Foo990) : Foo989 option =
        match foo with
        | Foo990.Foo foo -> Some foo
        | Foo990.Bar -> None

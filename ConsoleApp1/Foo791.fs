namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo791 =
    | Foo of Foo790
    | Bar

[<RequireQualifiedAccess>]
module Foo791 =
    let foo: Foo791 = Foo791.Foo Foo790.foo

    let tryGetFoo (foo: Foo791) : Foo790 option =
        match foo with
        | Foo791.Foo foo -> Some foo
        | Foo791.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo943 =
    | Foo of Foo942
    | Bar

[<RequireQualifiedAccess>]
module Foo943 =
    let foo: Foo943 = Foo943.Foo Foo942.foo

    let tryGetFoo (foo: Foo943) : Foo942 option =
        match foo with
        | Foo943.Foo foo -> Some foo
        | Foo943.Bar -> None

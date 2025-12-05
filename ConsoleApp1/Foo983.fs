namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo983 =
    | Foo of Foo982
    | Bar

[<RequireQualifiedAccess>]
module Foo983 =
    let foo: Foo983 = Foo983.Foo Foo982.foo

    let tryGetFoo (foo: Foo983) : Foo982 option =
        match foo with
        | Foo983.Foo foo -> Some foo
        | Foo983.Bar -> None

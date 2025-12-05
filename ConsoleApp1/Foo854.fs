namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo854 =
    | Foo of Foo853
    | Bar

[<RequireQualifiedAccess>]
module Foo854 =
    let foo: Foo854 = Foo854.Foo Foo853.foo

    let tryGetFoo (foo: Foo854) : Foo853 option =
        match foo with
        | Foo854.Foo foo -> Some foo
        | Foo854.Bar -> None

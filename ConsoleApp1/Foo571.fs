namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo571 =
    | Foo of Foo570
    | Bar

[<RequireQualifiedAccess>]
module Foo571 =
    let foo: Foo571 = Foo571.Foo Foo570.foo

    let tryGetFoo (foo: Foo571) : Foo570 option =
        match foo with
        | Foo571.Foo foo -> Some foo
        | Foo571.Bar -> None

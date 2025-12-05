namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo570 =
    | Foo of Foo569
    | Bar

[<RequireQualifiedAccess>]
module Foo570 =
    let foo: Foo570 = Foo570.Foo Foo569.foo

    let tryGetFoo (foo: Foo570) : Foo569 option =
        match foo with
        | Foo570.Foo foo -> Some foo
        | Foo570.Bar -> None

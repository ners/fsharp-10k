namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo370 =
    | Foo of Foo369
    | Bar

[<RequireQualifiedAccess>]
module Foo370 =
    let foo: Foo370 = Foo370.Foo Foo369.foo

    let tryGetFoo (foo: Foo370) : Foo369 option =
        match foo with
        | Foo370.Foo foo -> Some foo
        | Foo370.Bar -> None

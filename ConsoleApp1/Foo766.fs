namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo766 =
    | Foo of Foo765
    | Bar

[<RequireQualifiedAccess>]
module Foo766 =
    let foo: Foo766 = Foo766.Foo Foo765.foo

    let tryGetFoo (foo: Foo766) : Foo765 option =
        match foo with
        | Foo766.Foo foo -> Some foo
        | Foo766.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo765 =
    | Foo of Foo764
    | Bar

[<RequireQualifiedAccess>]
module Foo765 =
    let foo: Foo765 = Foo765.Foo Foo764.foo

    let tryGetFoo (foo: Foo765) : Foo764 option =
        match foo with
        | Foo765.Foo foo -> Some foo
        | Foo765.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9676 =
    | Foo of Foo9675
    | Bar

[<RequireQualifiedAccess>]
module Foo9676 =
    let foo: Foo9676 = Foo9676.Foo Foo9675.foo

    let tryGetFoo (foo: Foo9676) : Foo9675 option =
        match foo with
        | Foo9676.Foo foo -> Some foo
        | Foo9676.Bar -> None

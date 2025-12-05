namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9726 =
    | Foo of Foo9725
    | Bar

[<RequireQualifiedAccess>]
module Foo9726 =
    let foo: Foo9726 = Foo9726.Foo Foo9725.foo

    let tryGetFoo (foo: Foo9726) : Foo9725 option =
        match foo with
        | Foo9726.Foo foo -> Some foo
        | Foo9726.Bar -> None

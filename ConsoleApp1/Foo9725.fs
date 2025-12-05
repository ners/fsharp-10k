namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9725 =
    | Foo of Foo9724
    | Bar

[<RequireQualifiedAccess>]
module Foo9725 =
    let foo: Foo9725 = Foo9725.Foo Foo9724.foo

    let tryGetFoo (foo: Foo9725) : Foo9724 option =
        match foo with
        | Foo9725.Foo foo -> Some foo
        | Foo9725.Bar -> None

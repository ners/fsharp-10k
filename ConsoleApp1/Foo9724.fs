namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9724 =
    | Foo of Foo9723
    | Bar

[<RequireQualifiedAccess>]
module Foo9724 =
    let foo: Foo9724 = Foo9724.Foo Foo9723.foo

    let tryGetFoo (foo: Foo9724) : Foo9723 option =
        match foo with
        | Foo9724.Foo foo -> Some foo
        | Foo9724.Bar -> None

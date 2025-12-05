namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9747 =
    | Foo of Foo9746
    | Bar

[<RequireQualifiedAccess>]
module Foo9747 =
    let foo: Foo9747 = Foo9747.Foo Foo9746.foo

    let tryGetFoo (foo: Foo9747) : Foo9746 option =
        match foo with
        | Foo9747.Foo foo -> Some foo
        | Foo9747.Bar -> None

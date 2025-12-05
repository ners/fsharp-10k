namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9746 =
    | Foo of Foo9745
    | Bar

[<RequireQualifiedAccess>]
module Foo9746 =
    let foo: Foo9746 = Foo9746.Foo Foo9745.foo

    let tryGetFoo (foo: Foo9746) : Foo9745 option =
        match foo with
        | Foo9746.Foo foo -> Some foo
        | Foo9746.Bar -> None

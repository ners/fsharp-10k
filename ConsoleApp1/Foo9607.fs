namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9607 =
    | Foo of Foo9606
    | Bar

[<RequireQualifiedAccess>]
module Foo9607 =
    let foo: Foo9607 = Foo9607.Foo Foo9606.foo

    let tryGetFoo (foo: Foo9607) : Foo9606 option =
        match foo with
        | Foo9607.Foo foo -> Some foo
        | Foo9607.Bar -> None

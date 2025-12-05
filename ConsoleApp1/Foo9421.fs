namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9421 =
    | Foo of Foo9420
    | Bar

[<RequireQualifiedAccess>]
module Foo9421 =
    let foo: Foo9421 = Foo9421.Foo Foo9420.foo

    let tryGetFoo (foo: Foo9421) : Foo9420 option =
        match foo with
        | Foo9421.Foo foo -> Some foo
        | Foo9421.Bar -> None

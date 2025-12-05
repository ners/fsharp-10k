namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9809 =
    | Foo of Foo9808
    | Bar

[<RequireQualifiedAccess>]
module Foo9809 =
    let foo: Foo9809 = Foo9809.Foo Foo9808.foo

    let tryGetFoo (foo: Foo9809) : Foo9808 option =
        match foo with
        | Foo9809.Foo foo -> Some foo
        | Foo9809.Bar -> None

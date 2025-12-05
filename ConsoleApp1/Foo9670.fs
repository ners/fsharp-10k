namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9670 =
    | Foo of Foo9669
    | Bar

[<RequireQualifiedAccess>]
module Foo9670 =
    let foo: Foo9670 = Foo9670.Foo Foo9669.foo

    let tryGetFoo (foo: Foo9670) : Foo9669 option =
        match foo with
        | Foo9670.Foo foo -> Some foo
        | Foo9670.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9275 =
    | Foo of Foo9274
    | Bar

[<RequireQualifiedAccess>]
module Foo9275 =
    let foo: Foo9275 = Foo9275.Foo Foo9274.foo

    let tryGetFoo (foo: Foo9275) : Foo9274 option =
        match foo with
        | Foo9275.Foo foo -> Some foo
        | Foo9275.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9443 =
    | Foo of Foo9442
    | Bar

[<RequireQualifiedAccess>]
module Foo9443 =
    let foo: Foo9443 = Foo9443.Foo Foo9442.foo

    let tryGetFoo (foo: Foo9443) : Foo9442 option =
        match foo with
        | Foo9443.Foo foo -> Some foo
        | Foo9443.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9622 =
    | Foo of Foo9621
    | Bar

[<RequireQualifiedAccess>]
module Foo9622 =
    let foo: Foo9622 = Foo9622.Foo Foo9621.foo

    let tryGetFoo (foo: Foo9622) : Foo9621 option =
        match foo with
        | Foo9622.Foo foo -> Some foo
        | Foo9622.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9352 =
    | Foo of Foo9351
    | Bar

[<RequireQualifiedAccess>]
module Foo9352 =
    let foo: Foo9352 = Foo9352.Foo Foo9351.foo

    let tryGetFoo (foo: Foo9352) : Foo9351 option =
        match foo with
        | Foo9352.Foo foo -> Some foo
        | Foo9352.Bar -> None

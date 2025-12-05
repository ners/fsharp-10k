namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9762 =
    | Foo of Foo9761
    | Bar

[<RequireQualifiedAccess>]
module Foo9762 =
    let foo: Foo9762 = Foo9762.Foo Foo9761.foo

    let tryGetFoo (foo: Foo9762) : Foo9761 option =
        match foo with
        | Foo9762.Foo foo -> Some foo
        | Foo9762.Bar -> None

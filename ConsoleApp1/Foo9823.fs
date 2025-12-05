namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9823 =
    | Foo of Foo9822
    | Bar

[<RequireQualifiedAccess>]
module Foo9823 =
    let foo: Foo9823 = Foo9823.Foo Foo9822.foo

    let tryGetFoo (foo: Foo9823) : Foo9822 option =
        match foo with
        | Foo9823.Foo foo -> Some foo
        | Foo9823.Bar -> None

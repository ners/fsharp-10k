namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9850 =
    | Foo of Foo9849
    | Bar

[<RequireQualifiedAccess>]
module Foo9850 =
    let foo: Foo9850 = Foo9850.Foo Foo9849.foo

    let tryGetFoo (foo: Foo9850) : Foo9849 option =
        match foo with
        | Foo9850.Foo foo -> Some foo
        | Foo9850.Bar -> None

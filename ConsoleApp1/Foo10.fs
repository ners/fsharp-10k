namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo10 =
    | Foo of Foo9
    | Bar

[<RequireQualifiedAccess>]
module Foo10 =
    let foo: Foo10 = Foo10.Foo Foo9.foo

    let tryGetFoo (foo: Foo10) : Foo9 option =
        match foo with
        | Foo10.Foo foo -> Some foo
        | Foo10.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9148 =
    | Foo of Foo9147
    | Bar

[<RequireQualifiedAccess>]
module Foo9148 =
    let foo: Foo9148 = Foo9148.Foo Foo9147.foo

    let tryGetFoo (foo: Foo9148) : Foo9147 option =
        match foo with
        | Foo9148.Foo foo -> Some foo
        | Foo9148.Bar -> None

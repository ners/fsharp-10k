namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9704 =
    | Foo of Foo9703
    | Bar

[<RequireQualifiedAccess>]
module Foo9704 =
    let foo: Foo9704 = Foo9704.Foo Foo9703.foo

    let tryGetFoo (foo: Foo9704) : Foo9703 option =
        match foo with
        | Foo9704.Foo foo -> Some foo
        | Foo9704.Bar -> None

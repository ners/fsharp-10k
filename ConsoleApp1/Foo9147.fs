namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9147 =
    | Foo of Foo9146
    | Bar

[<RequireQualifiedAccess>]
module Foo9147 =
    let foo: Foo9147 = Foo9147.Foo Foo9146.foo

    let tryGetFoo (foo: Foo9147) : Foo9146 option =
        match foo with
        | Foo9147.Foo foo -> Some foo
        | Foo9147.Bar -> None

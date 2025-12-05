namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9705 =
    | Foo of Foo9704
    | Bar

[<RequireQualifiedAccess>]
module Foo9705 =
    let foo: Foo9705 = Foo9705.Foo Foo9704.foo

    let tryGetFoo (foo: Foo9705) : Foo9704 option =
        match foo with
        | Foo9705.Foo foo -> Some foo
        | Foo9705.Bar -> None

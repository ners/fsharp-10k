namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9433 =
    | Foo of Foo9432
    | Bar

[<RequireQualifiedAccess>]
module Foo9433 =
    let foo: Foo9433 = Foo9433.Foo Foo9432.foo

    let tryGetFoo (foo: Foo9433) : Foo9432 option =
        match foo with
        | Foo9433.Foo foo -> Some foo
        | Foo9433.Bar -> None

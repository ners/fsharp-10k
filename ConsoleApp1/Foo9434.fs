namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9434 =
    | Foo of Foo9433
    | Bar

[<RequireQualifiedAccess>]
module Foo9434 =
    let foo: Foo9434 = Foo9434.Foo Foo9433.foo

    let tryGetFoo (foo: Foo9434) : Foo9433 option =
        match foo with
        | Foo9434.Foo foo -> Some foo
        | Foo9434.Bar -> None

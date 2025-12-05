namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9202 =
    | Foo of Foo9201
    | Bar

[<RequireQualifiedAccess>]
module Foo9202 =
    let foo: Foo9202 = Foo9202.Foo Foo9201.foo

    let tryGetFoo (foo: Foo9202) : Foo9201 option =
        match foo with
        | Foo9202.Foo foo -> Some foo
        | Foo9202.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9986 =
    | Foo of Foo9985
    | Bar

[<RequireQualifiedAccess>]
module Foo9986 =
    let foo: Foo9986 = Foo9986.Foo Foo9985.foo

    let tryGetFoo (foo: Foo9986) : Foo9985 option =
        match foo with
        | Foo9986.Foo foo -> Some foo
        | Foo9986.Bar -> None

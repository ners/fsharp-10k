namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9775 =
    | Foo of Foo9774
    | Bar

[<RequireQualifiedAccess>]
module Foo9775 =
    let foo: Foo9775 = Foo9775.Foo Foo9774.foo

    let tryGetFoo (foo: Foo9775) : Foo9774 option =
        match foo with
        | Foo9775.Foo foo -> Some foo
        | Foo9775.Bar -> None

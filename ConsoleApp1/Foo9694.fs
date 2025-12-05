namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9694 =
    | Foo of Foo9693
    | Bar

[<RequireQualifiedAccess>]
module Foo9694 =
    let foo: Foo9694 = Foo9694.Foo Foo9693.foo

    let tryGetFoo (foo: Foo9694) : Foo9693 option =
        match foo with
        | Foo9694.Foo foo -> Some foo
        | Foo9694.Bar -> None

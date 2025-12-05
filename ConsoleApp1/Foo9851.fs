namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9851 =
    | Foo of Foo9850
    | Bar

[<RequireQualifiedAccess>]
module Foo9851 =
    let foo: Foo9851 = Foo9851.Foo Foo9850.foo

    let tryGetFoo (foo: Foo9851) : Foo9850 option =
        match foo with
        | Foo9851.Foo foo -> Some foo
        | Foo9851.Bar -> None

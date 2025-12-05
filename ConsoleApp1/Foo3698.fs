namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3698 =
    | Foo of Foo3697
    | Bar

[<RequireQualifiedAccess>]
module Foo3698 =
    let foo: Foo3698 = Foo3698.Foo Foo3697.foo

    let tryGetFoo (foo: Foo3698) : Foo3697 option =
        match foo with
        | Foo3698.Foo foo -> Some foo
        | Foo3698.Bar -> None

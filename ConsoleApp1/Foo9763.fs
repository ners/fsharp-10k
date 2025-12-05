namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9763 =
    | Foo of Foo9762
    | Bar

[<RequireQualifiedAccess>]
module Foo9763 =
    let foo: Foo9763 = Foo9763.Foo Foo9762.foo

    let tryGetFoo (foo: Foo9763) : Foo9762 option =
        match foo with
        | Foo9763.Foo foo -> Some foo
        | Foo9763.Bar -> None

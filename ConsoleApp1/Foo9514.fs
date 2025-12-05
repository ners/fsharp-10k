namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9514 =
    | Foo of Foo9513
    | Bar

[<RequireQualifiedAccess>]
module Foo9514 =
    let foo: Foo9514 = Foo9514.Foo Foo9513.foo

    let tryGetFoo (foo: Foo9514) : Foo9513 option =
        match foo with
        | Foo9514.Foo foo -> Some foo
        | Foo9514.Bar -> None

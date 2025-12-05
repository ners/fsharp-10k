namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9784 =
    | Foo of Foo9783
    | Bar

[<RequireQualifiedAccess>]
module Foo9784 =
    let foo: Foo9784 = Foo9784.Foo Foo9783.foo

    let tryGetFoo (foo: Foo9784) : Foo9783 option =
        match foo with
        | Foo9784.Foo foo -> Some foo
        | Foo9784.Bar -> None

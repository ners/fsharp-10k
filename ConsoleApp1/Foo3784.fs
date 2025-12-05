namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3784 =
    | Foo of Foo3783
    | Bar

[<RequireQualifiedAccess>]
module Foo3784 =
    let foo: Foo3784 = Foo3784.Foo Foo3783.foo

    let tryGetFoo (foo: Foo3784) : Foo3783 option =
        match foo with
        | Foo3784.Foo foo -> Some foo
        | Foo3784.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3765 =
    | Foo of Foo3764
    | Bar

[<RequireQualifiedAccess>]
module Foo3765 =
    let foo: Foo3765 = Foo3765.Foo Foo3764.foo

    let tryGetFoo (foo: Foo3765) : Foo3764 option =
        match foo with
        | Foo3765.Foo foo -> Some foo
        | Foo3765.Bar -> None

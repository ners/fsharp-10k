namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo697 =
    | Foo of Foo696
    | Bar

[<RequireQualifiedAccess>]
module Foo697 =
    let foo: Foo697 = Foo697.Foo Foo696.foo

    let tryGetFoo (foo: Foo697) : Foo696 option =
        match foo with
        | Foo697.Foo foo -> Some foo
        | Foo697.Bar -> None

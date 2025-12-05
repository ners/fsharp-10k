namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3514 =
    | Foo of Foo3513
    | Bar

[<RequireQualifiedAccess>]
module Foo3514 =
    let foo: Foo3514 = Foo3514.Foo Foo3513.foo

    let tryGetFoo (foo: Foo3514) : Foo3513 option =
        match foo with
        | Foo3514.Foo foo -> Some foo
        | Foo3514.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4684 =
    | Foo of Foo4683
    | Bar

[<RequireQualifiedAccess>]
module Foo4684 =
    let foo: Foo4684 = Foo4684.Foo Foo4683.foo

    let tryGetFoo (foo: Foo4684) : Foo4683 option =
        match foo with
        | Foo4684.Foo foo -> Some foo
        | Foo4684.Bar -> None

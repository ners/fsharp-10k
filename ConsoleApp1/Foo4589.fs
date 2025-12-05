namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4589 =
    | Foo of Foo4588
    | Bar

[<RequireQualifiedAccess>]
module Foo4589 =
    let foo: Foo4589 = Foo4589.Foo Foo4588.foo

    let tryGetFoo (foo: Foo4589) : Foo4588 option =
        match foo with
        | Foo4589.Foo foo -> Some foo
        | Foo4589.Bar -> None

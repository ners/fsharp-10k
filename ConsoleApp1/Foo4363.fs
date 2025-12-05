namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4363 =
    | Foo of Foo4362
    | Bar

[<RequireQualifiedAccess>]
module Foo4363 =
    let foo: Foo4363 = Foo4363.Foo Foo4362.foo

    let tryGetFoo (foo: Foo4363) : Foo4362 option =
        match foo with
        | Foo4363.Foo foo -> Some foo
        | Foo4363.Bar -> None

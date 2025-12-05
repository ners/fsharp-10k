namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4351 =
    | Foo of Foo4350
    | Bar

[<RequireQualifiedAccess>]
module Foo4351 =
    let foo: Foo4351 = Foo4351.Foo Foo4350.foo

    let tryGetFoo (foo: Foo4351) : Foo4350 option =
        match foo with
        | Foo4351.Foo foo -> Some foo
        | Foo4351.Bar -> None

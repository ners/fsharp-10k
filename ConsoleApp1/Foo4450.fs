namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4450 =
    | Foo of Foo4449
    | Bar

[<RequireQualifiedAccess>]
module Foo4450 =
    let foo: Foo4450 = Foo4450.Foo Foo4449.foo

    let tryGetFoo (foo: Foo4450) : Foo4449 option =
        match foo with
        | Foo4450.Foo foo -> Some foo
        | Foo4450.Bar -> None

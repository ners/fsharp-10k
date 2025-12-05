namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3214 =
    | Foo of Foo3213
    | Bar

[<RequireQualifiedAccess>]
module Foo3214 =
    let foo: Foo3214 = Foo3214.Foo Foo3213.foo

    let tryGetFoo (foo: Foo3214) : Foo3213 option =
        match foo with
        | Foo3214.Foo foo -> Some foo
        | Foo3214.Bar -> None

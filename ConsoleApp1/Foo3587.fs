namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3587 =
    | Foo of Foo3586
    | Bar

[<RequireQualifiedAccess>]
module Foo3587 =
    let foo: Foo3587 = Foo3587.Foo Foo3586.foo

    let tryGetFoo (foo: Foo3587) : Foo3586 option =
        match foo with
        | Foo3587.Foo foo -> Some foo
        | Foo3587.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo147 =
    | Foo of Foo146
    | Bar

[<RequireQualifiedAccess>]
module Foo147 =
    let foo: Foo147 = Foo147.Foo Foo146.foo

    let tryGetFoo (foo: Foo147) : Foo146 option =
        match foo with
        | Foo147.Foo foo -> Some foo
        | Foo147.Bar -> None

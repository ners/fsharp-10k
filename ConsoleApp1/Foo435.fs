namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo435 =
    | Foo of Foo434
    | Bar

[<RequireQualifiedAccess>]
module Foo435 =
    let foo: Foo435 = Foo435.Foo Foo434.foo

    let tryGetFoo (foo: Foo435) : Foo434 option =
        match foo with
        | Foo435.Foo foo -> Some foo
        | Foo435.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8685 =
    | Foo of Foo8684
    | Bar

[<RequireQualifiedAccess>]
module Foo8685 =
    let foo: Foo8685 = Foo8685.Foo Foo8684.foo

    let tryGetFoo (foo: Foo8685) : Foo8684 option =
        match foo with
        | Foo8685.Foo foo -> Some foo
        | Foo8685.Bar -> None

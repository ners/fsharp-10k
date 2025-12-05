namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo402 =
    | Foo of Foo401
    | Bar

[<RequireQualifiedAccess>]
module Foo402 =
    let foo: Foo402 = Foo402.Foo Foo401.foo

    let tryGetFoo (foo: Foo402) : Foo401 option =
        match foo with
        | Foo402.Foo foo -> Some foo
        | Foo402.Bar -> None

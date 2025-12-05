namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo434 =
    | Foo of Foo433
    | Bar

[<RequireQualifiedAccess>]
module Foo434 =
    let foo: Foo434 = Foo434.Foo Foo433.foo

    let tryGetFoo (foo: Foo434) : Foo433 option =
        match foo with
        | Foo434.Foo foo -> Some foo
        | Foo434.Bar -> None

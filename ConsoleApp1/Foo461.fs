namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo461 =
    | Foo of Foo460
    | Bar

[<RequireQualifiedAccess>]
module Foo461 =
    let foo: Foo461 = Foo461.Foo Foo460.foo

    let tryGetFoo (foo: Foo461) : Foo460 option =
        match foo with
        | Foo461.Foo foo -> Some foo
        | Foo461.Bar -> None

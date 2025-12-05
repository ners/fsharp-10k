namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo363 =
    | Foo of Foo362
    | Bar

[<RequireQualifiedAccess>]
module Foo363 =
    let foo: Foo363 = Foo363.Foo Foo362.foo

    let tryGetFoo (foo: Foo363) : Foo362 option =
        match foo with
        | Foo363.Foo foo -> Some foo
        | Foo363.Bar -> None

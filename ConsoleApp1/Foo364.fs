namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo364 =
    | Foo of Foo363
    | Bar

[<RequireQualifiedAccess>]
module Foo364 =
    let foo: Foo364 = Foo364.Foo Foo363.foo

    let tryGetFoo (foo: Foo364) : Foo363 option =
        match foo with
        | Foo364.Foo foo -> Some foo
        | Foo364.Bar -> None

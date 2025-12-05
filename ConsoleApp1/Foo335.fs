namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo335 =
    | Foo of Foo334
    | Bar

[<RequireQualifiedAccess>]
module Foo335 =
    let foo: Foo335 = Foo335.Foo Foo334.foo

    let tryGetFoo (foo: Foo335) : Foo334 option =
        match foo with
        | Foo335.Foo foo -> Some foo
        | Foo335.Bar -> None

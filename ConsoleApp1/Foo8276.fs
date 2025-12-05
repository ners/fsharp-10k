namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8276 =
    | Foo of Foo8275
    | Bar

[<RequireQualifiedAccess>]
module Foo8276 =
    let foo: Foo8276 = Foo8276.Foo Foo8275.foo

    let tryGetFoo (foo: Foo8276) : Foo8275 option =
        match foo with
        | Foo8276.Foo foo -> Some foo
        | Foo8276.Bar -> None

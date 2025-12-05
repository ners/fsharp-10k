namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8640 =
    | Foo of Foo8639
    | Bar

[<RequireQualifiedAccess>]
module Foo8640 =
    let foo: Foo8640 = Foo8640.Foo Foo8639.foo

    let tryGetFoo (foo: Foo8640) : Foo8639 option =
        match foo with
        | Foo8640.Foo foo -> Some foo
        | Foo8640.Bar -> None

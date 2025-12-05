namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8503 =
    | Foo of Foo8502
    | Bar

[<RequireQualifiedAccess>]
module Foo8503 =
    let foo: Foo8503 = Foo8503.Foo Foo8502.foo

    let tryGetFoo (foo: Foo8503) : Foo8502 option =
        match foo with
        | Foo8503.Foo foo -> Some foo
        | Foo8503.Bar -> None

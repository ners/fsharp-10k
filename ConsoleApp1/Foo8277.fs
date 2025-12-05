namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8277 =
    | Foo of Foo8276
    | Bar

[<RequireQualifiedAccess>]
module Foo8277 =
    let foo: Foo8277 = Foo8277.Foo Foo8276.foo

    let tryGetFoo (foo: Foo8277) : Foo8276 option =
        match foo with
        | Foo8277.Foo foo -> Some foo
        | Foo8277.Bar -> None

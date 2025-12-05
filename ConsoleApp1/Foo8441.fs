namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8441 =
    | Foo of Foo8440
    | Bar

[<RequireQualifiedAccess>]
module Foo8441 =
    let foo: Foo8441 = Foo8441.Foo Foo8440.foo

    let tryGetFoo (foo: Foo8441) : Foo8440 option =
        match foo with
        | Foo8441.Foo foo -> Some foo
        | Foo8441.Bar -> None

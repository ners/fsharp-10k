namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8488 =
    | Foo of Foo8487
    | Bar

[<RequireQualifiedAccess>]
module Foo8488 =
    let foo: Foo8488 = Foo8488.Foo Foo8487.foo

    let tryGetFoo (foo: Foo8488) : Foo8487 option =
        match foo with
        | Foo8488.Foo foo -> Some foo
        | Foo8488.Bar -> None

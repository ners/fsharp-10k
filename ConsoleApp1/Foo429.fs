namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo429 =
    | Foo of Foo428
    | Bar

[<RequireQualifiedAccess>]
module Foo429 =
    let foo: Foo429 = Foo429.Foo Foo428.foo

    let tryGetFoo (foo: Foo429) : Foo428 option =
        match foo with
        | Foo429.Foo foo -> Some foo
        | Foo429.Bar -> None

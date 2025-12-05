namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6429 =
    | Foo of Foo6428
    | Bar

[<RequireQualifiedAccess>]
module Foo6429 =
    let foo: Foo6429 = Foo6429.Foo Foo6428.foo

    let tryGetFoo (foo: Foo6429) : Foo6428 option =
        match foo with
        | Foo6429.Foo foo -> Some foo
        | Foo6429.Bar -> None

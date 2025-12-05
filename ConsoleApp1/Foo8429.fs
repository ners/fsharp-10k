namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8429 =
    | Foo of Foo8428
    | Bar

[<RequireQualifiedAccess>]
module Foo8429 =
    let foo: Foo8429 = Foo8429.Foo Foo8428.foo

    let tryGetFoo (foo: Foo8429) : Foo8428 option =
        match foo with
        | Foo8429.Foo foo -> Some foo
        | Foo8429.Bar -> None

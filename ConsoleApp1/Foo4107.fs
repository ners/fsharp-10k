namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4107 =
    | Foo of Foo4106
    | Bar

[<RequireQualifiedAccess>]
module Foo4107 =
    let foo: Foo4107 = Foo4107.Foo Foo4106.foo

    let tryGetFoo (foo: Foo4107) : Foo4106 option =
        match foo with
        | Foo4107.Foo foo -> Some foo
        | Foo4107.Bar -> None

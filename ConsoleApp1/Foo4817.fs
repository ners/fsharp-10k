namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4817 =
    | Foo of Foo4816
    | Bar

[<RequireQualifiedAccess>]
module Foo4817 =
    let foo: Foo4817 = Foo4817.Foo Foo4816.foo

    let tryGetFoo (foo: Foo4817) : Foo4816 option =
        match foo with
        | Foo4817.Foo foo -> Some foo
        | Foo4817.Bar -> None

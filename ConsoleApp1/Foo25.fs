namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo25 =
    | Foo of Foo24
    | Bar

[<RequireQualifiedAccess>]
module Foo25 =
    let foo: Foo25 = Foo25.Foo Foo24.foo

    let tryGetFoo (foo: Foo25) : Foo24 option =
        match foo with
        | Foo25.Foo foo -> Some foo
        | Foo25.Bar -> None

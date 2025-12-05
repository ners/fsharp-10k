namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo650 =
    | Foo of Foo649
    | Bar

[<RequireQualifiedAccess>]
module Foo650 =
    let foo: Foo650 = Foo650.Foo Foo649.foo

    let tryGetFoo (foo: Foo650) : Foo649 option =
        match foo with
        | Foo650.Foo foo -> Some foo
        | Foo650.Bar -> None

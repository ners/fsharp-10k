namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo828 =
    | Foo of Foo827
    | Bar

[<RequireQualifiedAccess>]
module Foo828 =
    let foo: Foo828 = Foo828.Foo Foo827.foo

    let tryGetFoo (foo: Foo828) : Foo827 option =
        match foo with
        | Foo828.Foo foo -> Some foo
        | Foo828.Bar -> None

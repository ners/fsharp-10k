namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo542 =
    | Foo of Foo541
    | Bar

[<RequireQualifiedAccess>]
module Foo542 =
    let foo: Foo542 = Foo542.Foo Foo541.foo

    let tryGetFoo (foo: Foo542) : Foo541 option =
        match foo with
        | Foo542.Foo foo -> Some foo
        | Foo542.Bar -> None

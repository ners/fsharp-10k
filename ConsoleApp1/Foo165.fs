namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo165 =
    | Foo of Foo164
    | Bar

[<RequireQualifiedAccess>]
module Foo165 =
    let foo: Foo165 = Foo165.Foo Foo164.foo

    let tryGetFoo (foo: Foo165) : Foo164 option =
        match foo with
        | Foo165.Foo foo -> Some foo
        | Foo165.Bar -> None

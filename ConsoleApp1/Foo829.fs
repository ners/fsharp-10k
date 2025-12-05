namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo829 =
    | Foo of Foo828
    | Bar

[<RequireQualifiedAccess>]
module Foo829 =
    let foo: Foo829 = Foo829.Foo Foo828.foo

    let tryGetFoo (foo: Foo829) : Foo828 option =
        match foo with
        | Foo829.Foo foo -> Some foo
        | Foo829.Bar -> None

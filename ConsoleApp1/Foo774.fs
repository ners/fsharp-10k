namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo774 =
    | Foo of Foo773
    | Bar

[<RequireQualifiedAccess>]
module Foo774 =
    let foo: Foo774 = Foo774.Foo Foo773.foo

    let tryGetFoo (foo: Foo774) : Foo773 option =
        match foo with
        | Foo774.Foo foo -> Some foo
        | Foo774.Bar -> None

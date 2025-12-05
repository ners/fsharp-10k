namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo775 =
    | Foo of Foo774
    | Bar

[<RequireQualifiedAccess>]
module Foo775 =
    let foo: Foo775 = Foo775.Foo Foo774.foo

    let tryGetFoo (foo: Foo775) : Foo774 option =
        match foo with
        | Foo775.Foo foo -> Some foo
        | Foo775.Bar -> None

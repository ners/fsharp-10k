namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo842 =
    | Foo of Foo841
    | Bar

[<RequireQualifiedAccess>]
module Foo842 =
    let foo: Foo842 = Foo842.Foo Foo841.foo

    let tryGetFoo (foo: Foo842) : Foo841 option =
        match foo with
        | Foo842.Foo foo -> Some foo
        | Foo842.Bar -> None

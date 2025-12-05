namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo322 =
    | Foo of Foo321
    | Bar

[<RequireQualifiedAccess>]
module Foo322 =
    let foo: Foo322 = Foo322.Foo Foo321.foo

    let tryGetFoo (foo: Foo322) : Foo321 option =
        match foo with
        | Foo322.Foo foo -> Some foo
        | Foo322.Bar -> None

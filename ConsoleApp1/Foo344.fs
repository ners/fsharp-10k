namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo344 =
    | Foo of Foo343
    | Bar

[<RequireQualifiedAccess>]
module Foo344 =
    let foo: Foo344 = Foo344.Foo Foo343.foo

    let tryGetFoo (foo: Foo344) : Foo343 option =
        match foo with
        | Foo344.Foo foo -> Some foo
        | Foo344.Bar -> None

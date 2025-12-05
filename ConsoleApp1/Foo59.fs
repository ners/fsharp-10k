namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo59 =
    | Foo of Foo58
    | Bar

[<RequireQualifiedAccess>]
module Foo59 =
    let foo: Foo59 = Foo59.Foo Foo58.foo

    let tryGetFoo (foo: Foo59) : Foo58 option =
        match foo with
        | Foo59.Foo foo -> Some foo
        | Foo59.Bar -> None

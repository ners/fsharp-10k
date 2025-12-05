namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo60 =
    | Foo of Foo59
    | Bar

[<RequireQualifiedAccess>]
module Foo60 =
    let foo: Foo60 = Foo60.Foo Foo59.foo

    let tryGetFoo (foo: Foo60) : Foo59 option =
        match foo with
        | Foo60.Foo foo -> Some foo
        | Foo60.Bar -> None

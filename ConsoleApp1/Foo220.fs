namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo220 =
    | Foo of Foo219
    | Bar

[<RequireQualifiedAccess>]
module Foo220 =
    let foo: Foo220 = Foo220.Foo Foo219.foo

    let tryGetFoo (foo: Foo220) : Foo219 option =
        match foo with
        | Foo220.Foo foo -> Some foo
        | Foo220.Bar -> None

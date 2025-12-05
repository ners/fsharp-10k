namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo485 =
    | Foo of Foo484
    | Bar

[<RequireQualifiedAccess>]
module Foo485 =
    let foo: Foo485 = Foo485.Foo Foo484.foo

    let tryGetFoo (foo: Foo485) : Foo484 option =
        match foo with
        | Foo485.Foo foo -> Some foo
        | Foo485.Bar -> None

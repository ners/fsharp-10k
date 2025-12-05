namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3260 =
    | Foo of Foo3259
    | Bar

[<RequireQualifiedAccess>]
module Foo3260 =
    let foo: Foo3260 = Foo3260.Foo Foo3259.foo

    let tryGetFoo (foo: Foo3260) : Foo3259 option =
        match foo with
        | Foo3260.Foo foo -> Some foo
        | Foo3260.Bar -> None

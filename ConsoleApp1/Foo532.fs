namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo532 =
    | Foo of Foo531
    | Bar

[<RequireQualifiedAccess>]
module Foo532 =
    let foo: Foo532 = Foo532.Foo Foo531.foo

    let tryGetFoo (foo: Foo532) : Foo531 option =
        match foo with
        | Foo532.Foo foo -> Some foo
        | Foo532.Bar -> None

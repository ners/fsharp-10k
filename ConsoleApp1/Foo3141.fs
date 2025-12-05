namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3141 =
    | Foo of Foo3140
    | Bar

[<RequireQualifiedAccess>]
module Foo3141 =
    let foo: Foo3141 = Foo3141.Foo Foo3140.foo

    let tryGetFoo (foo: Foo3141) : Foo3140 option =
        match foo with
        | Foo3141.Foo foo -> Some foo
        | Foo3141.Bar -> None

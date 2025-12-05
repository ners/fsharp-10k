namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3263 =
    | Foo of Foo3262
    | Bar

[<RequireQualifiedAccess>]
module Foo3263 =
    let foo: Foo3263 = Foo3263.Foo Foo3262.foo

    let tryGetFoo (foo: Foo3263) : Foo3262 option =
        match foo with
        | Foo3263.Foo foo -> Some foo
        | Foo3263.Bar -> None

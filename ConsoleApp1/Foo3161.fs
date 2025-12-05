namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3161 =
    | Foo of Foo3160
    | Bar

[<RequireQualifiedAccess>]
module Foo3161 =
    let foo: Foo3161 = Foo3161.Foo Foo3160.foo

    let tryGetFoo (foo: Foo3161) : Foo3160 option =
        match foo with
        | Foo3161.Foo foo -> Some foo
        | Foo3161.Bar -> None

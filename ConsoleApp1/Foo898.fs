namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo898 =
    | Foo of Foo897
    | Bar

[<RequireQualifiedAccess>]
module Foo898 =
    let foo: Foo898 = Foo898.Foo Foo897.foo

    let tryGetFoo (foo: Foo898) : Foo897 option =
        match foo with
        | Foo898.Foo foo -> Some foo
        | Foo898.Bar -> None

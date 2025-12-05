namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3187 =
    | Foo of Foo3186
    | Bar

[<RequireQualifiedAccess>]
module Foo3187 =
    let foo: Foo3187 = Foo3187.Foo Foo3186.foo

    let tryGetFoo (foo: Foo3187) : Foo3186 option =
        match foo with
        | Foo3187.Foo foo -> Some foo
        | Foo3187.Bar -> None

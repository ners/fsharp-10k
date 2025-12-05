namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo235 =
    | Foo of Foo234
    | Bar

[<RequireQualifiedAccess>]
module Foo235 =
    let foo: Foo235 = Foo235.Foo Foo234.foo

    let tryGetFoo (foo: Foo235) : Foo234 option =
        match foo with
        | Foo235.Foo foo -> Some foo
        | Foo235.Bar -> None

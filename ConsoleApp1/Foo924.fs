namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo924 =
    | Foo of Foo923
    | Bar

[<RequireQualifiedAccess>]
module Foo924 =
    let foo: Foo924 = Foo924.Foo Foo923.foo

    let tryGetFoo (foo: Foo924) : Foo923 option =
        match foo with
        | Foo924.Foo foo -> Some foo
        | Foo924.Bar -> None

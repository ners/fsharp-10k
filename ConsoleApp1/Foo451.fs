namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo451 =
    | Foo of Foo450
    | Bar

[<RequireQualifiedAccess>]
module Foo451 =
    let foo: Foo451 = Foo451.Foo Foo450.foo

    let tryGetFoo (foo: Foo451) : Foo450 option =
        match foo with
        | Foo451.Foo foo -> Some foo
        | Foo451.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo452 =
    | Foo of Foo451
    | Bar

[<RequireQualifiedAccess>]
module Foo452 =
    let foo: Foo452 = Foo452.Foo Foo451.foo

    let tryGetFoo (foo: Foo452) : Foo451 option =
        match foo with
        | Foo452.Foo foo -> Some foo
        | Foo452.Bar -> None

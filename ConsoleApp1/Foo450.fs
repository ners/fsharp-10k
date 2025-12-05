namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo450 =
    | Foo of Foo449
    | Bar

[<RequireQualifiedAccess>]
module Foo450 =
    let foo: Foo450 = Foo450.Foo Foo449.foo

    let tryGetFoo (foo: Foo450) : Foo449 option =
        match foo with
        | Foo450.Foo foo -> Some foo
        | Foo450.Bar -> None

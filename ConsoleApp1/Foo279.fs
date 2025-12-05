namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo279 =
    | Foo of Foo278
    | Bar

[<RequireQualifiedAccess>]
module Foo279 =
    let foo: Foo279 = Foo279.Foo Foo278.foo

    let tryGetFoo (foo: Foo279) : Foo278 option =
        match foo with
        | Foo279.Foo foo -> Some foo
        | Foo279.Bar -> None

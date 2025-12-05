namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5020 =
    | Foo of Foo5019
    | Bar

[<RequireQualifiedAccess>]
module Foo5020 =
    let foo: Foo5020 = Foo5020.Foo Foo5019.foo

    let tryGetFoo (foo: Foo5020) : Foo5019 option =
        match foo with
        | Foo5020.Foo foo -> Some foo
        | Foo5020.Bar -> None

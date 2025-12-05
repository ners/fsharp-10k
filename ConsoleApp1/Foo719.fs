namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo719 =
    | Foo of Foo718
    | Bar

[<RequireQualifiedAccess>]
module Foo719 =
    let foo: Foo719 = Foo719.Foo Foo718.foo

    let tryGetFoo (foo: Foo719) : Foo718 option =
        match foo with
        | Foo719.Foo foo -> Some foo
        | Foo719.Bar -> None

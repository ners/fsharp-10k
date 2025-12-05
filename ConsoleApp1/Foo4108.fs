namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4108 =
    | Foo of Foo4107
    | Bar

[<RequireQualifiedAccess>]
module Foo4108 =
    let foo: Foo4108 = Foo4108.Foo Foo4107.foo

    let tryGetFoo (foo: Foo4108) : Foo4107 option =
        match foo with
        | Foo4108.Foo foo -> Some foo
        | Foo4108.Bar -> None

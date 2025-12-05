namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4165 =
    | Foo of Foo4164
    | Bar

[<RequireQualifiedAccess>]
module Foo4165 =
    let foo: Foo4165 = Foo4165.Foo Foo4164.foo

    let tryGetFoo (foo: Foo4165) : Foo4164 option =
        match foo with
        | Foo4165.Foo foo -> Some foo
        | Foo4165.Bar -> None

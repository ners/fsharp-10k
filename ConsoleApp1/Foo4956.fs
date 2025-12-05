namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4956 =
    | Foo of Foo4955
    | Bar

[<RequireQualifiedAccess>]
module Foo4956 =
    let foo: Foo4956 = Foo4956.Foo Foo4955.foo

    let tryGetFoo (foo: Foo4956) : Foo4955 option =
        match foo with
        | Foo4956.Foo foo -> Some foo
        | Foo4956.Bar -> None

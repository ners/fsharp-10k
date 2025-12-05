namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8956 =
    | Foo of Foo8955
    | Bar

[<RequireQualifiedAccess>]
module Foo8956 =
    let foo: Foo8956 = Foo8956.Foo Foo8955.foo

    let tryGetFoo (foo: Foo8956) : Foo8955 option =
        match foo with
        | Foo8956.Foo foo -> Some foo
        | Foo8956.Bar -> None

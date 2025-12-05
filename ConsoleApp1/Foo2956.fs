namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2956 =
    | Foo of Foo2955
    | Bar

[<RequireQualifiedAccess>]
module Foo2956 =
    let foo: Foo2956 = Foo2956.Foo Foo2955.foo

    let tryGetFoo (foo: Foo2956) : Foo2955 option =
        match foo with
        | Foo2956.Foo foo -> Some foo
        | Foo2956.Bar -> None

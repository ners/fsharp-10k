namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1956 =
    | Foo of Foo1955
    | Bar

[<RequireQualifiedAccess>]
module Foo1956 =
    let foo: Foo1956 = Foo1956.Foo Foo1955.foo

    let tryGetFoo (foo: Foo1956) : Foo1955 option =
        match foo with
        | Foo1956.Foo foo -> Some foo
        | Foo1956.Bar -> None

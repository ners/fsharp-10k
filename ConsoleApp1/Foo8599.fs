namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8599 =
    | Foo of Foo8598
    | Bar

[<RequireQualifiedAccess>]
module Foo8599 =
    let foo: Foo8599 = Foo8599.Foo Foo8598.foo

    let tryGetFoo (foo: Foo8599) : Foo8598 option =
        match foo with
        | Foo8599.Foo foo -> Some foo
        | Foo8599.Bar -> None

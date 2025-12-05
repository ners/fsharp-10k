namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4493 =
    | Foo of Foo4492
    | Bar

[<RequireQualifiedAccess>]
module Foo4493 =
    let foo: Foo4493 = Foo4493.Foo Foo4492.foo

    let tryGetFoo (foo: Foo4493) : Foo4492 option =
        match foo with
        | Foo4493.Foo foo -> Some foo
        | Foo4493.Bar -> None

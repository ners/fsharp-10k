namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo512 =
    | Foo of Foo511
    | Bar

[<RequireQualifiedAccess>]
module Foo512 =
    let foo: Foo512 = Foo512.Foo Foo511.foo

    let tryGetFoo (foo: Foo512) : Foo511 option =
        match foo with
        | Foo512.Foo foo -> Some foo
        | Foo512.Bar -> None

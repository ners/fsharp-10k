namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8512 =
    | Foo of Foo8511
    | Bar

[<RequireQualifiedAccess>]
module Foo8512 =
    let foo: Foo8512 = Foo8512.Foo Foo8511.foo

    let tryGetFoo (foo: Foo8512) : Foo8511 option =
        match foo with
        | Foo8512.Foo foo -> Some foo
        | Foo8512.Bar -> None

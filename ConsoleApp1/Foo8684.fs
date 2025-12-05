namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8684 =
    | Foo of Foo8683
    | Bar

[<RequireQualifiedAccess>]
module Foo8684 =
    let foo: Foo8684 = Foo8684.Foo Foo8683.foo

    let tryGetFoo (foo: Foo8684) : Foo8683 option =
        match foo with
        | Foo8684.Foo foo -> Some foo
        | Foo8684.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo365 =
    | Foo of Foo364
    | Bar

[<RequireQualifiedAccess>]
module Foo365 =
    let foo: Foo365 = Foo365.Foo Foo364.foo

    let tryGetFoo (foo: Foo365) : Foo364 option =
        match foo with
        | Foo365.Foo foo -> Some foo
        | Foo365.Bar -> None

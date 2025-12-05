namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo526 =
    | Foo of Foo525
    | Bar

[<RequireQualifiedAccess>]
module Foo526 =
    let foo: Foo526 = Foo526.Foo Foo525.foo

    let tryGetFoo (foo: Foo526) : Foo525 option =
        match foo with
        | Foo526.Foo foo -> Some foo
        | Foo526.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8752 =
    | Foo of Foo8751
    | Bar

[<RequireQualifiedAccess>]
module Foo8752 =
    let foo: Foo8752 = Foo8752.Foo Foo8751.foo

    let tryGetFoo (foo: Foo8752) : Foo8751 option =
        match foo with
        | Foo8752.Foo foo -> Some foo
        | Foo8752.Bar -> None

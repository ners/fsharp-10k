namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo763 =
    | Foo of Foo762
    | Bar

[<RequireQualifiedAccess>]
module Foo763 =
    let foo: Foo763 = Foo763.Foo Foo762.foo

    let tryGetFoo (foo: Foo763) : Foo762 option =
        match foo with
        | Foo763.Foo foo -> Some foo
        | Foo763.Bar -> None

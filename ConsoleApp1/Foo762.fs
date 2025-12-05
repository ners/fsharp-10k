namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo762 =
    | Foo of Foo761
    | Bar

[<RequireQualifiedAccess>]
module Foo762 =
    let foo: Foo762 = Foo762.Foo Foo761.foo

    let tryGetFoo (foo: Foo762) : Foo761 option =
        match foo with
        | Foo762.Foo foo -> Some foo
        | Foo762.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4738 =
    | Foo of Foo4737
    | Bar

[<RequireQualifiedAccess>]
module Foo4738 =
    let foo: Foo4738 = Foo4738.Foo Foo4737.foo

    let tryGetFoo (foo: Foo4738) : Foo4737 option =
        match foo with
        | Foo4738.Foo foo -> Some foo
        | Foo4738.Bar -> None

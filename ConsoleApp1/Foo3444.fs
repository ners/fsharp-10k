namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3444 =
    | Foo of Foo3443
    | Bar

[<RequireQualifiedAccess>]
module Foo3444 =
    let foo: Foo3444 = Foo3444.Foo Foo3443.foo

    let tryGetFoo (foo: Foo3444) : Foo3443 option =
        match foo with
        | Foo3444.Foo foo -> Some foo
        | Foo3444.Bar -> None

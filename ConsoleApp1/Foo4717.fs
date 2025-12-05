namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4717 =
    | Foo of Foo4716
    | Bar

[<RequireQualifiedAccess>]
module Foo4717 =
    let foo: Foo4717 = Foo4717.Foo Foo4716.foo

    let tryGetFoo (foo: Foo4717) : Foo4716 option =
        match foo with
        | Foo4717.Foo foo -> Some foo
        | Foo4717.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4087 =
    | Foo of Foo4086
    | Bar

[<RequireQualifiedAccess>]
module Foo4087 =
    let foo: Foo4087 = Foo4087.Foo Foo4086.foo

    let tryGetFoo (foo: Foo4087) : Foo4086 option =
        match foo with
        | Foo4087.Foo foo -> Some foo
        | Foo4087.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4444 =
    | Foo of Foo4443
    | Bar

[<RequireQualifiedAccess>]
module Foo4444 =
    let foo: Foo4444 = Foo4444.Foo Foo4443.foo

    let tryGetFoo (foo: Foo4444) : Foo4443 option =
        match foo with
        | Foo4444.Foo foo -> Some foo
        | Foo4444.Bar -> None

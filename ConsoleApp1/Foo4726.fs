namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4726 =
    | Foo of Foo4725
    | Bar

[<RequireQualifiedAccess>]
module Foo4726 =
    let foo: Foo4726 = Foo4726.Foo Foo4725.foo

    let tryGetFoo (foo: Foo4726) : Foo4725 option =
        match foo with
        | Foo4726.Foo foo -> Some foo
        | Foo4726.Bar -> None

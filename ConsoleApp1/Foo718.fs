namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo718 =
    | Foo of Foo717
    | Bar

[<RequireQualifiedAccess>]
module Foo718 =
    let foo: Foo718 = Foo718.Foo Foo717.foo

    let tryGetFoo (foo: Foo718) : Foo717 option =
        match foo with
        | Foo718.Foo foo -> Some foo
        | Foo718.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4716 =
    | Foo of Foo4715
    | Bar

[<RequireQualifiedAccess>]
module Foo4716 =
    let foo: Foo4716 = Foo4716.Foo Foo4715.foo

    let tryGetFoo (foo: Foo4716) : Foo4715 option =
        match foo with
        | Foo4716.Foo foo -> Some foo
        | Foo4716.Bar -> None

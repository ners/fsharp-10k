namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4810 =
    | Foo of Foo4809
    | Bar

[<RequireQualifiedAccess>]
module Foo4810 =
    let foo: Foo4810 = Foo4810.Foo Foo4809.foo

    let tryGetFoo (foo: Foo4810) : Foo4809 option =
        match foo with
        | Foo4810.Foo foo -> Some foo
        | Foo4810.Bar -> None

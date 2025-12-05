namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4588 =
    | Foo of Foo4587
    | Bar

[<RequireQualifiedAccess>]
module Foo4588 =
    let foo: Foo4588 = Foo4588.Foo Foo4587.foo

    let tryGetFoo (foo: Foo4588) : Foo4587 option =
        match foo with
        | Foo4588.Foo foo -> Some foo
        | Foo4588.Bar -> None

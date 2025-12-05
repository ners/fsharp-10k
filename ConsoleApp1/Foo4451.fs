namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4451 =
    | Foo of Foo4450
    | Bar

[<RequireQualifiedAccess>]
module Foo4451 =
    let foo: Foo4451 = Foo4451.Foo Foo4450.foo

    let tryGetFoo (foo: Foo4451) : Foo4450 option =
        match foo with
        | Foo4451.Foo foo -> Some foo
        | Foo4451.Bar -> None

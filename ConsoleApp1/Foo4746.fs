namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4746 =
    | Foo of Foo4745
    | Bar

[<RequireQualifiedAccess>]
module Foo4746 =
    let foo: Foo4746 = Foo4746.Foo Foo4745.foo

    let tryGetFoo (foo: Foo4746) : Foo4745 option =
        match foo with
        | Foo4746.Foo foo -> Some foo
        | Foo4746.Bar -> None

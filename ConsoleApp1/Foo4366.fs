namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4366 =
    | Foo of Foo4365
    | Bar

[<RequireQualifiedAccess>]
module Foo4366 =
    let foo: Foo4366 = Foo4366.Foo Foo4365.foo

    let tryGetFoo (foo: Foo4366) : Foo4365 option =
        match foo with
        | Foo4366.Foo foo -> Some foo
        | Foo4366.Bar -> None

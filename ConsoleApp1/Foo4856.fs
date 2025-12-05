namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4856 =
    | Foo of Foo4855
    | Bar

[<RequireQualifiedAccess>]
module Foo4856 =
    let foo: Foo4856 = Foo4856.Foo Foo4855.foo

    let tryGetFoo (foo: Foo4856) : Foo4855 option =
        match foo with
        | Foo4856.Foo foo -> Some foo
        | Foo4856.Bar -> None

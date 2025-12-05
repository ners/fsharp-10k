namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4653 =
    | Foo of Foo4652
    | Bar

[<RequireQualifiedAccess>]
module Foo4653 =
    let foo: Foo4653 = Foo4653.Foo Foo4652.foo

    let tryGetFoo (foo: Foo4653) : Foo4652 option =
        match foo with
        | Foo4653.Foo foo -> Some foo
        | Foo4653.Bar -> None

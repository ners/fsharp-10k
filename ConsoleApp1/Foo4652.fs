namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4652 =
    | Foo of Foo4651
    | Bar

[<RequireQualifiedAccess>]
module Foo4652 =
    let foo: Foo4652 = Foo4652.Foo Foo4651.foo

    let tryGetFoo (foo: Foo4652) : Foo4651 option =
        match foo with
        | Foo4652.Foo foo -> Some foo
        | Foo4652.Bar -> None

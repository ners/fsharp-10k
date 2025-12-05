namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4965 =
    | Foo of Foo4964
    | Bar

[<RequireQualifiedAccess>]
module Foo4965 =
    let foo: Foo4965 = Foo4965.Foo Foo4964.foo

    let tryGetFoo (foo: Foo4965) : Foo4964 option =
        match foo with
        | Foo4965.Foo foo -> Some foo
        | Foo4965.Bar -> None

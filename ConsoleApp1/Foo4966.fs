namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4966 =
    | Foo of Foo4965
    | Bar

[<RequireQualifiedAccess>]
module Foo4966 =
    let foo: Foo4966 = Foo4966.Foo Foo4965.foo

    let tryGetFoo (foo: Foo4966) : Foo4965 option =
        match foo with
        | Foo4966.Foo foo -> Some foo
        | Foo4966.Bar -> None

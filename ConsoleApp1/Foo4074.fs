namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4074 =
    | Foo of Foo4073
    | Bar

[<RequireQualifiedAccess>]
module Foo4074 =
    let foo: Foo4074 = Foo4074.Foo Foo4073.foo

    let tryGetFoo (foo: Foo4074) : Foo4073 option =
        match foo with
        | Foo4074.Foo foo -> Some foo
        | Foo4074.Bar -> None

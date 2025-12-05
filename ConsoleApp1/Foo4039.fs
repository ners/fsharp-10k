namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4039 =
    | Foo of Foo4038
    | Bar

[<RequireQualifiedAccess>]
module Foo4039 =
    let foo: Foo4039 = Foo4039.Foo Foo4038.foo

    let tryGetFoo (foo: Foo4039) : Foo4038 option =
        match foo with
        | Foo4039.Foo foo -> Some foo
        | Foo4039.Bar -> None

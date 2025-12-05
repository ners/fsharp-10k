namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4742 =
    | Foo of Foo4741
    | Bar

[<RequireQualifiedAccess>]
module Foo4742 =
    let foo: Foo4742 = Foo4742.Foo Foo4741.foo

    let tryGetFoo (foo: Foo4742) : Foo4741 option =
        match foo with
        | Foo4742.Foo foo -> Some foo
        | Foo4742.Bar -> None

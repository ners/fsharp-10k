namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4743 =
    | Foo of Foo4742
    | Bar

[<RequireQualifiedAccess>]
module Foo4743 =
    let foo: Foo4743 = Foo4743.Foo Foo4742.foo

    let tryGetFoo (foo: Foo4743) : Foo4742 option =
        match foo with
        | Foo4743.Foo foo -> Some foo
        | Foo4743.Bar -> None

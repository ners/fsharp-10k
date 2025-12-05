namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4429 =
    | Foo of Foo4428
    | Bar

[<RequireQualifiedAccess>]
module Foo4429 =
    let foo: Foo4429 = Foo4429.Foo Foo4428.foo

    let tryGetFoo (foo: Foo4429) : Foo4428 option =
        match foo with
        | Foo4429.Foo foo -> Some foo
        | Foo4429.Bar -> None

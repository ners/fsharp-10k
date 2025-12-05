namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4769 =
    | Foo of Foo4768
    | Bar

[<RequireQualifiedAccess>]
module Foo4769 =
    let foo: Foo4769 = Foo4769.Foo Foo4768.foo

    let tryGetFoo (foo: Foo4769) : Foo4768 option =
        match foo with
        | Foo4769.Foo foo -> Some foo
        | Foo4769.Bar -> None

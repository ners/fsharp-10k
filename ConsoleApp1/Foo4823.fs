namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4823 =
    | Foo of Foo4822
    | Bar

[<RequireQualifiedAccess>]
module Foo4823 =
    let foo: Foo4823 = Foo4823.Foo Foo4822.foo

    let tryGetFoo (foo: Foo4823) : Foo4822 option =
        match foo with
        | Foo4823.Foo foo -> Some foo
        | Foo4823.Bar -> None

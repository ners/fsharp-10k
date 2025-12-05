namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4822 =
    | Foo of Foo4821
    | Bar

[<RequireQualifiedAccess>]
module Foo4822 =
    let foo: Foo4822 = Foo4822.Foo Foo4821.foo

    let tryGetFoo (foo: Foo4822) : Foo4821 option =
        match foo with
        | Foo4822.Foo foo -> Some foo
        | Foo4822.Bar -> None

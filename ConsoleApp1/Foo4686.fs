namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4686 =
    | Foo of Foo4685
    | Bar

[<RequireQualifiedAccess>]
module Foo4686 =
    let foo: Foo4686 = Foo4686.Foo Foo4685.foo

    let tryGetFoo (foo: Foo4686) : Foo4685 option =
        match foo with
        | Foo4686.Foo foo -> Some foo
        | Foo4686.Bar -> None

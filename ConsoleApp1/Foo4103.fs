namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4103 =
    | Foo of Foo4102
    | Bar

[<RequireQualifiedAccess>]
module Foo4103 =
    let foo: Foo4103 = Foo4103.Foo Foo4102.foo

    let tryGetFoo (foo: Foo4103) : Foo4102 option =
        match foo with
        | Foo4103.Foo foo -> Some foo
        | Foo4103.Bar -> None

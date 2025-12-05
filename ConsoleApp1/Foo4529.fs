namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4529 =
    | Foo of Foo4528
    | Bar

[<RequireQualifiedAccess>]
module Foo4529 =
    let foo: Foo4529 = Foo4529.Foo Foo4528.foo

    let tryGetFoo (foo: Foo4529) : Foo4528 option =
        match foo with
        | Foo4529.Foo foo -> Some foo
        | Foo4529.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4633 =
    | Foo of Foo4632
    | Bar

[<RequireQualifiedAccess>]
module Foo4633 =
    let foo: Foo4633 = Foo4633.Foo Foo4632.foo

    let tryGetFoo (foo: Foo4633) : Foo4632 option =
        match foo with
        | Foo4633.Foo foo -> Some foo
        | Foo4633.Bar -> None

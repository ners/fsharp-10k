namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4423 =
    | Foo of Foo4422
    | Bar

[<RequireQualifiedAccess>]
module Foo4423 =
    let foo: Foo4423 = Foo4423.Foo Foo4422.foo

    let tryGetFoo (foo: Foo4423) : Foo4422 option =
        match foo with
        | Foo4423.Foo foo -> Some foo
        | Foo4423.Bar -> None

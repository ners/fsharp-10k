namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4630 =
    | Foo of Foo4629
    | Bar

[<RequireQualifiedAccess>]
module Foo4630 =
    let foo: Foo4630 = Foo4630.Foo Foo4629.foo

    let tryGetFoo (foo: Foo4630) : Foo4629 option =
        match foo with
        | Foo4630.Foo foo -> Some foo
        | Foo4630.Bar -> None

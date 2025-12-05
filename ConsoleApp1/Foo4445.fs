namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4445 =
    | Foo of Foo4444
    | Bar

[<RequireQualifiedAccess>]
module Foo4445 =
    let foo: Foo4445 = Foo4445.Foo Foo4444.foo

    let tryGetFoo (foo: Foo4445) : Foo4444 option =
        match foo with
        | Foo4445.Foo foo -> Some foo
        | Foo4445.Bar -> None

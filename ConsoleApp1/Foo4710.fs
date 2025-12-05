namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4710 =
    | Foo of Foo4709
    | Bar

[<RequireQualifiedAccess>]
module Foo4710 =
    let foo: Foo4710 = Foo4710.Foo Foo4709.foo

    let tryGetFoo (foo: Foo4710) : Foo4709 option =
        match foo with
        | Foo4710.Foo foo -> Some foo
        | Foo4710.Bar -> None

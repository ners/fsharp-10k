namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4213 =
    | Foo of Foo4212
    | Bar

[<RequireQualifiedAccess>]
module Foo4213 =
    let foo: Foo4213 = Foo4213.Foo Foo4212.foo

    let tryGetFoo (foo: Foo4213) : Foo4212 option =
        match foo with
        | Foo4213.Foo foo -> Some foo
        | Foo4213.Bar -> None

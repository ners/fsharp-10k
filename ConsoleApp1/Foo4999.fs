namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4999 =
    | Foo of Foo4998
    | Bar

[<RequireQualifiedAccess>]
module Foo4999 =
    let foo: Foo4999 = Foo4999.Foo Foo4998.foo

    let tryGetFoo (foo: Foo4999) : Foo4998 option =
        match foo with
        | Foo4999.Foo foo -> Some foo
        | Foo4999.Bar -> None

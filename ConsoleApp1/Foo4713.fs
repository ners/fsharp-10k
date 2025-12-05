namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4713 =
    | Foo of Foo4712
    | Bar

[<RequireQualifiedAccess>]
module Foo4713 =
    let foo: Foo4713 = Foo4713.Foo Foo4712.foo

    let tryGetFoo (foo: Foo4713) : Foo4712 option =
        match foo with
        | Foo4713.Foo foo -> Some foo
        | Foo4713.Bar -> None

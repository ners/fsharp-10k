namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4081 =
    | Foo of Foo4080
    | Bar

[<RequireQualifiedAccess>]
module Foo4081 =
    let foo: Foo4081 = Foo4081.Foo Foo4080.foo

    let tryGetFoo (foo: Foo4081) : Foo4080 option =
        match foo with
        | Foo4081.Foo foo -> Some foo
        | Foo4081.Bar -> None

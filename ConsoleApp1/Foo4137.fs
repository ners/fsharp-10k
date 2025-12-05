namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4137 =
    | Foo of Foo4136
    | Bar

[<RequireQualifiedAccess>]
module Foo4137 =
    let foo: Foo4137 = Foo4137.Foo Foo4136.foo

    let tryGetFoo (foo: Foo4137) : Foo4136 option =
        match foo with
        | Foo4137.Foo foo -> Some foo
        | Foo4137.Bar -> None

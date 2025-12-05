namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4620 =
    | Foo of Foo4619
    | Bar

[<RequireQualifiedAccess>]
module Foo4620 =
    let foo: Foo4620 = Foo4620.Foo Foo4619.foo

    let tryGetFoo (foo: Foo4620) : Foo4619 option =
        match foo with
        | Foo4620.Foo foo -> Some foo
        | Foo4620.Bar -> None

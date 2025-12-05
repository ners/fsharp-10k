namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4570 =
    | Foo of Foo4569
    | Bar

[<RequireQualifiedAccess>]
module Foo4570 =
    let foo: Foo4570 = Foo4570.Foo Foo4569.foo

    let tryGetFoo (foo: Foo4570) : Foo4569 option =
        match foo with
        | Foo4570.Foo foo -> Some foo
        | Foo4570.Bar -> None

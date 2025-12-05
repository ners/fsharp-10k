namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo620 =
    | Foo of Foo619
    | Bar

[<RequireQualifiedAccess>]
module Foo620 =
    let foo: Foo620 = Foo620.Foo Foo619.foo

    let tryGetFoo (foo: Foo620) : Foo619 option =
        match foo with
        | Foo620.Foo foo -> Some foo
        | Foo620.Bar -> None

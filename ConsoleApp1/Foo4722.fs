namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4722 =
    | Foo of Foo4721
    | Bar

[<RequireQualifiedAccess>]
module Foo4722 =
    let foo: Foo4722 = Foo4722.Foo Foo4721.foo

    let tryGetFoo (foo: Foo4722) : Foo4721 option =
        match foo with
        | Foo4722.Foo foo -> Some foo
        | Foo4722.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4829 =
    | Foo of Foo4828
    | Bar

[<RequireQualifiedAccess>]
module Foo4829 =
    let foo: Foo4829 = Foo4829.Foo Foo4828.foo

    let tryGetFoo (foo: Foo4829) : Foo4828 option =
        match foo with
        | Foo4829.Foo foo -> Some foo
        | Foo4829.Bar -> None

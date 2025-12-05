namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5894 =
    | Foo of Foo5893
    | Bar

[<RequireQualifiedAccess>]
module Foo5894 =
    let foo: Foo5894 = Foo5894.Foo Foo5893.foo

    let tryGetFoo (foo: Foo5894) : Foo5893 option =
        match foo with
        | Foo5894.Foo foo -> Some foo
        | Foo5894.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5055 =
    | Foo of Foo5054
    | Bar

[<RequireQualifiedAccess>]
module Foo5055 =
    let foo: Foo5055 = Foo5055.Foo Foo5054.foo

    let tryGetFoo (foo: Foo5055) : Foo5054 option =
        match foo with
        | Foo5055.Foo foo -> Some foo
        | Foo5055.Bar -> None

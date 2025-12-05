namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo894 =
    | Foo of Foo893
    | Bar

[<RequireQualifiedAccess>]
module Foo894 =
    let foo: Foo894 = Foo894.Foo Foo893.foo

    let tryGetFoo (foo: Foo894) : Foo893 option =
        match foo with
        | Foo894.Foo foo -> Some foo
        | Foo894.Bar -> None

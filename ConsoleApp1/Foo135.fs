namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo135 =
    | Foo of Foo134
    | Bar

[<RequireQualifiedAccess>]
module Foo135 =
    let foo: Foo135 = Foo135.Foo Foo134.foo

    let tryGetFoo (foo: Foo135) : Foo134 option =
        match foo with
        | Foo135.Foo foo -> Some foo
        | Foo135.Bar -> None

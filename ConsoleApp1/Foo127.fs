namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo127 =
    | Foo of Foo126
    | Bar

[<RequireQualifiedAccess>]
module Foo127 =
    let foo: Foo127 = Foo127.Foo Foo126.foo

    let tryGetFoo (foo: Foo127) : Foo126 option =
        match foo with
        | Foo127.Foo foo -> Some foo
        | Foo127.Bar -> None

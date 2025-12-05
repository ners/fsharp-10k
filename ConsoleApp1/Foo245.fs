namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo245 =
    | Foo of Foo244
    | Bar

[<RequireQualifiedAccess>]
module Foo245 =
    let foo: Foo245 = Foo245.Foo Foo244.foo

    let tryGetFoo (foo: Foo245) : Foo244 option =
        match foo with
        | Foo245.Foo foo -> Some foo
        | Foo245.Bar -> None

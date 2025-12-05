namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3257 =
    | Foo of Foo3256
    | Bar

[<RequireQualifiedAccess>]
module Foo3257 =
    let foo: Foo3257 = Foo3257.Foo Foo3256.foo

    let tryGetFoo (foo: Foo3257) : Foo3256 option =
        match foo with
        | Foo3257.Foo foo -> Some foo
        | Foo3257.Bar -> None

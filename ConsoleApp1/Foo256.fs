namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo256 =
    | Foo of Foo255
    | Bar

[<RequireQualifiedAccess>]
module Foo256 =
    let foo: Foo256 = Foo256.Foo Foo255.foo

    let tryGetFoo (foo: Foo256) : Foo255 option =
        match foo with
        | Foo256.Foo foo -> Some foo
        | Foo256.Bar -> None
